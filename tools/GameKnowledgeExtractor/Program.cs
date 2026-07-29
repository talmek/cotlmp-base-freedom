using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

internal static class Program
{
    private static readonly IReadOnlyDictionary<string, string[]> CategoryTerms =
        new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["planting"] =
            [
                "plant", "seed", "farm", "crop", "plot", "soil", "fertil", "harvest", "water", "sow"
            ],
            ["followers"] =
            [
                "follower", "cultist", "bless", "inspire", "intimidate", "thought", "mind", "confess",
                "loyal", "interaction", "interactor"
            ],
            ["dialogue-ui-camera"] =
            [
                "dialog", "conversation", "menu", "popup", "selector", "choice", "camera", "zoom", "closeup",
                "close-up", "inputlock", "freeze", "modal"
            ],
            ["multiplayer-ownership"] =
            [
                "coop", "co-op", "multiplayer", "player", "owner", "slot", "rewired", "controller", "input"
            ]
        };

    private static int Main(string[] args)
    {
        try
        {
            Options options = Options.Parse(args);
            Directory.CreateDirectory(Path.GetDirectoryName(options.FullOutputPath)!);
            Directory.CreateDirectory(Path.GetDirectoryName(options.FilteredOutputPath)!);
            Directory.CreateDirectory(Path.GetDirectoryName(options.MarkdownOutputPath)!);

            var assemblies = new List<AssemblyIndex>();
            foreach (string assemblyPath in options.AssemblyPaths)
            {
                assemblies.Add(ReadAssembly(assemblyPath));
            }

            var fullReport = new KnowledgeReport
            {
                GeneratedAtUtc = DateTimeOffset.UtcNow,
                Categories = CategoryTerms.ToDictionary(pair => pair.Key, pair => pair.Value),
                Assemblies = assemblies
            };

            var filteredReport = new KnowledgeReport
            {
                GeneratedAtUtc = fullReport.GeneratedAtUtc,
                Categories = fullReport.Categories,
                Assemblies = assemblies
                    .Select(FilterAssembly)
                    .Where(assembly => assembly.Types.Count > 0)
                    .ToList()
            };

            JsonSerializerOptions jsonOptions = new()
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            File.WriteAllText(
                options.FullOutputPath,
                JsonSerializer.Serialize(fullReport, jsonOptions),
                new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

            File.WriteAllText(
                options.FilteredOutputPath,
                JsonSerializer.Serialize(filteredReport, jsonOptions),
                new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

            File.WriteAllText(
                options.MarkdownOutputPath,
                RenderMarkdown(filteredReport),
                new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

            Console.WriteLine($"Assemblies indexed: {assemblies.Count}");
            Console.WriteLine($"Types indexed locally: {assemblies.Sum(assembly => assembly.Types.Count)}");
            Console.WriteLine($"Relevant types exported: {filteredReport.Assemblies.Sum(assembly => assembly.Types.Count)}");
            Console.WriteLine($"Full local index: {options.FullOutputPath}");
            Console.WriteLine($"Sanitized JSON: {options.FilteredOutputPath}");
            Console.WriteLine($"Sanitized Markdown: {options.MarkdownOutputPath}");
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.Message);
            return 1;
        }
    }

    private static AssemblyIndex ReadAssembly(string assemblyPath)
    {
        string fullPath = Path.GetFullPath(assemblyPath);
        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException($"Assembly not found: {fullPath}", fullPath);
        }

        using FileStream stream = File.OpenRead(fullPath);
        using var peReader = new PEReader(stream, PEStreamOptions.LeaveOpen);
        if (!peReader.HasMetadata)
        {
            throw new InvalidDataException($"Assembly has no readable .NET metadata: {fullPath}");
        }

        MetadataReader reader = peReader.GetMetadataReader();
        string assemblyName = Path.GetFileNameWithoutExtension(fullPath);
        string? assemblyVersion = null;

        if (reader.IsAssembly)
        {
            AssemblyDefinition definition = reader.GetAssemblyDefinition();
            assemblyName = reader.GetString(definition.Name);
            assemblyVersion = definition.Version.ToString();
        }

        var types = new List<TypeIndex>();
        foreach (TypeDefinitionHandle typeHandle in reader.TypeDefinitions)
        {
            TypeDefinition definition = reader.GetTypeDefinition(typeHandle);
            string typeName = reader.GetString(definition.Name);
            if (string.Equals(typeName, "<Module>", StringComparison.Ordinal))
            {
                continue;
            }

            string fullName = GetTypeFullName(reader, typeHandle);
            string baseType = ResolveTypeName(reader, definition.BaseType);

            var methods = new List<MemberIndex>();
            foreach (MethodDefinitionHandle methodHandle in definition.GetMethods())
            {
                MethodDefinition method = reader.GetMethodDefinition(methodHandle);
                string methodName = reader.GetString(method.Name);
                int parameterCount = method.GetParameters()
                    .Select(reader.GetParameter)
                    .Count(parameter => parameter.SequenceNumber > 0);

                methods.Add(new MemberIndex
                {
                    Name = methodName,
                    Kind = "method",
                    Modifiers = DescribeMethodAttributes(method.Attributes),
                    ParameterCount = parameterCount,
                    GenericArity = method.GetGenericParameters().Count
                });
            }

            var fields = new List<MemberIndex>();
            foreach (FieldDefinitionHandle fieldHandle in definition.GetFields())
            {
                FieldDefinition field = reader.GetFieldDefinition(fieldHandle);
                fields.Add(new MemberIndex
                {
                    Name = reader.GetString(field.Name),
                    Kind = "field",
                    Modifiers = DescribeFieldAttributes(field.Attributes)
                });
            }

            string searchableText = string.Join(
                " ",
                new[] { fullName, baseType }
                    .Concat(methods.Select(method => method.Name))
                    .Concat(fields.Select(field => field.Name)));

            List<string> categories = CategoryTerms
                .Where(category => category.Value.Any(term =>
                    searchableText.Contains(term, StringComparison.OrdinalIgnoreCase)))
                .Select(category => category.Key)
                .OrderBy(category => category, StringComparer.OrdinalIgnoreCase)
                .ToList();

            types.Add(new TypeIndex
            {
                FullName = fullName,
                BaseType = baseType,
                Modifiers = DescribeTypeAttributes(definition.Attributes),
                Categories = categories,
                Methods = methods
                    .OrderBy(method => method.Name, StringComparer.OrdinalIgnoreCase)
                    .ThenBy(method => method.ParameterCount)
                    .ToList(),
                Fields = fields
                    .OrderBy(field => field.Name, StringComparer.OrdinalIgnoreCase)
                    .ToList()
            });
        }

        FileInfo fileInfo = new(fullPath);
        return new AssemblyIndex
        {
            Name = assemblyName,
            Version = assemblyVersion,
            FileName = fileInfo.Name,
            Sha256 = ComputeSha256(fullPath),
            SizeBytes = fileInfo.Length,
            Types = types
                .OrderBy(type => type.FullName, StringComparer.OrdinalIgnoreCase)
                .ToList()
        };
    }

    private static AssemblyIndex FilterAssembly(AssemblyIndex source)
    {
        return new AssemblyIndex
        {
            Name = source.Name,
            Version = source.Version,
            FileName = source.FileName,
            Sha256 = source.Sha256,
            SizeBytes = source.SizeBytes,
            Types = source.Types
                .Where(type => type.Categories.Count > 0)
                .Select(type => new TypeIndex
                {
                    FullName = type.FullName,
                    BaseType = type.BaseType,
                    Modifiers = type.Modifiers,
                    Categories = type.Categories,
                    Methods = SelectRelevantMembers(type.Methods),
                    Fields = SelectRelevantMembers(type.Fields)
                })
                .ToList()
        };
    }

    private static List<MemberIndex> SelectRelevantMembers(IReadOnlyCollection<MemberIndex> members)
    {
        string[] allTerms = CategoryTerms.Values.SelectMany(terms => terms).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        List<MemberIndex> relevant = members
            .Where(member => allTerms.Any(term => member.Name.Contains(term, StringComparison.OrdinalIgnoreCase)))
            .Take(120)
            .ToList();

        if (relevant.Count < 40)
        {
            foreach (MemberIndex member in members.Take(40))
            {
                if (relevant.All(existing =>
                    !string.Equals(existing.Kind, member.Kind, StringComparison.Ordinal) ||
                    !string.Equals(existing.Name, member.Name, StringComparison.Ordinal) ||
                    existing.ParameterCount != member.ParameterCount))
                {
                    relevant.Add(member);
                }
            }
        }

        return relevant
            .OrderBy(member => member.Kind, StringComparer.OrdinalIgnoreCase)
            .ThenBy(member => member.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(member => member.ParameterCount)
            .Take(120)
            .ToList();
    }

    private static string RenderMarkdown(KnowledgeReport report)
    {
        var builder = new StringBuilder();
        builder.AppendLine("# Game Knowledge Pack — índice sanitizado");
        builder.AppendLine();
        builder.AppendLine($"Gerado em UTC: `{report.GeneratedAtUtc:O}`");
        builder.AppendLine();
        builder.AppendLine("Este relatório contém somente metadados: nomes de assemblies, tipos, métodos, campos e relações de herança. Não contém corpos de métodos nem código decompilado.");
        builder.AppendLine();
        builder.AppendLine("## Assemblies");
        builder.AppendLine();

        foreach (AssemblyIndex assembly in report.Assemblies)
        {
            builder.AppendLine($"- `{assembly.FileName}` — assembly `{assembly.Name}`, versão `{assembly.Version ?? "<indisponível>"}`, SHA-256 `{assembly.Sha256}`, tipos relevantes `{assembly.Types.Count}`.");
        }

        foreach (KeyValuePair<string, string[]> category in report.Categories.OrderBy(pair => pair.Key, StringComparer.OrdinalIgnoreCase))
        {
            List<(AssemblyIndex Assembly, TypeIndex Type)> matches = report.Assemblies
                .SelectMany(assembly => assembly.Types
                    .Where(type => type.Categories.Contains(category.Key, StringComparer.OrdinalIgnoreCase))
                    .Select(type => (assembly, type)))
                .OrderBy(item => item.type.FullName, StringComparer.OrdinalIgnoreCase)
                .ToList();

            builder.AppendLine();
            builder.AppendLine($"## {category.Key}");
            builder.AppendLine();
            builder.AppendLine($"Termos: `{string.Join("`, `", category.Value)}`");
            builder.AppendLine();

            if (matches.Count == 0)
            {
                builder.AppendLine("Nenhum tipo correspondente.");
                continue;
            }

            foreach ((AssemblyIndex assembly, TypeIndex type) in matches.Take(200))
            {
                builder.AppendLine($"### `{type.FullName}`");
                builder.AppendLine();
                builder.AppendLine($"Assembly: `{assembly.FileName}`  ");
                builder.AppendLine($"Base: `{type.BaseType}`  ");
                builder.AppendLine($"Modificadores: `{type.Modifiers}`");
                builder.AppendLine();

                if (type.Fields.Count > 0)
                {
                    builder.AppendLine("Campos relevantes:");
                    foreach (MemberIndex field in type.Fields.Take(60))
                    {
                        builder.AppendLine($"- `{field.Modifiers} {field.Name}`");
                    }
                    builder.AppendLine();
                }

                if (type.Methods.Count > 0)
                {
                    builder.AppendLine("Métodos relevantes:");
                    foreach (MemberIndex method in type.Methods.Take(80))
                    {
                        string genericSuffix = method.GenericArity > 0 ? $"<{method.GenericArity}>" : string.Empty;
                        builder.AppendLine($"- `{method.Modifiers} {method.Name}{genericSuffix}(parâmetros: {method.ParameterCount})`");
                    }
                    builder.AppendLine();
                }
            }
        }

        return builder.ToString();
    }

    private static string GetTypeFullName(MetadataReader reader, TypeDefinitionHandle handle)
    {
        TypeDefinition definition = reader.GetTypeDefinition(handle);
        string name = reader.GetString(definition.Name);
        TypeDefinitionHandle declaringType = definition.GetDeclaringType();
        if (!declaringType.IsNil)
        {
            return $"{GetTypeFullName(reader, declaringType)}+{name}";
        }

        string typeNamespace = reader.GetString(definition.Namespace);
        return string.IsNullOrEmpty(typeNamespace) ? name : $"{typeNamespace}.{name}";
    }

    private static string ResolveTypeName(MetadataReader reader, EntityHandle handle)
    {
        if (handle.IsNil)
        {
            return "<none>";
        }

        return handle.Kind switch
        {
            HandleKind.TypeDefinition => GetTypeFullName(reader, (TypeDefinitionHandle)handle),
            HandleKind.TypeReference => ResolveTypeReference(reader, (TypeReferenceHandle)handle),
            HandleKind.TypeSpecification => "<type-specification>",
            _ => $"<{handle.Kind}>"
        };
    }

    private static string ResolveTypeReference(MetadataReader reader, TypeReferenceHandle handle)
    {
        TypeReference reference = reader.GetTypeReference(handle);
        string name = reader.GetString(reference.Name);
        string typeNamespace = reader.GetString(reference.Namespace);
        return string.IsNullOrEmpty(typeNamespace) ? name : $"{typeNamespace}.{name}";
    }

    private static string DescribeTypeAttributes(TypeAttributes attributes)
    {
        var values = new List<string>();
        values.Add((attributes & TypeAttributes.VisibilityMask) switch
        {
            TypeAttributes.Public or TypeAttributes.NestedPublic => "public",
            TypeAttributes.NestedFamily => "protected",
            TypeAttributes.NestedFamORAssem => "protected-internal",
            TypeAttributes.NotPublic or TypeAttributes.NestedAssembly => "internal",
            TypeAttributes.NestedPrivate => "private",
            _ => "unknown-visibility"
        });

        if ((attributes & TypeAttributes.Abstract) != 0) values.Add("abstract");
        if ((attributes & TypeAttributes.Sealed) != 0) values.Add("sealed");
        if ((attributes & TypeAttributes.Interface) != 0) values.Add("interface");
        return string.Join(' ', values);
    }

    private static string DescribeMethodAttributes(MethodAttributes attributes)
    {
        var values = new List<string>();
        values.Add((attributes & MethodAttributes.MemberAccessMask) switch
        {
            MethodAttributes.Public => "public",
            MethodAttributes.Family => "protected",
            MethodAttributes.FamORAssem => "protected-internal",
            MethodAttributes.Assembly => "internal",
            MethodAttributes.Private => "private",
            _ => "unknown-visibility"
        });

        if ((attributes & MethodAttributes.Static) != 0) values.Add("static");
        if ((attributes & MethodAttributes.Abstract) != 0) values.Add("abstract");
        else if ((attributes & MethodAttributes.Virtual) != 0) values.Add("virtual");
        if ((attributes & MethodAttributes.SpecialName) != 0) values.Add("special-name");
        return string.Join(' ', values);
    }

    private static string DescribeFieldAttributes(FieldAttributes attributes)
    {
        var values = new List<string>();
        values.Add((attributes & FieldAttributes.FieldAccessMask) switch
        {
            FieldAttributes.Public => "public",
            FieldAttributes.Family => "protected",
            FieldAttributes.FamORAssem => "protected-internal",
            FieldAttributes.Assembly => "internal",
            FieldAttributes.Private => "private",
            _ => "unknown-visibility"
        });

        if ((attributes & FieldAttributes.Static) != 0) values.Add("static");
        if ((attributes & FieldAttributes.InitOnly) != 0) values.Add("readonly");
        if ((attributes & FieldAttributes.Literal) != 0) values.Add("const");
        return string.Join(' ', values);
    }

    private static string ComputeSha256(string path)
    {
        using FileStream stream = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
    }

    private sealed class Options
    {
        internal required string FullOutputPath { get; init; }
        internal required string FilteredOutputPath { get; init; }
        internal required string MarkdownOutputPath { get; init; }
        internal required IReadOnlyList<string> AssemblyPaths { get; init; }

        internal static Options Parse(IReadOnlyList<string> args)
        {
            string? fullOutput = null;
            string? filteredOutput = null;
            string? markdownOutput = null;
            var assemblies = new List<string>();

            for (int index = 0; index < args.Count; index++)
            {
                string argument = args[index];
                string ReadValue()
                {
                    if (++index >= args.Count)
                    {
                        throw new ArgumentException($"Missing value after {argument}.");
                    }
                    return args[index];
                }

                switch (argument)
                {
                    case "--output-full":
                        fullOutput = ReadValue();
                        break;
                    case "--output-filtered":
                        filteredOutput = ReadValue();
                        break;
                    case "--output-markdown":
                        markdownOutput = ReadValue();
                        break;
                    case "--assembly":
                        assemblies.Add(ReadValue());
                        break;
                    default:
                        throw new ArgumentException($"Unknown argument: {argument}");
                }
            }

            if (assemblies.Count == 0)
            {
                throw new ArgumentException("At least one --assembly path is required.");
            }

            if (string.IsNullOrWhiteSpace(fullOutput) ||
                string.IsNullOrWhiteSpace(filteredOutput) ||
                string.IsNullOrWhiteSpace(markdownOutput))
            {
                throw new ArgumentException("--output-full, --output-filtered and --output-markdown are required.");
            }

            return new Options
            {
                FullOutputPath = Path.GetFullPath(fullOutput),
                FilteredOutputPath = Path.GetFullPath(filteredOutput),
                MarkdownOutputPath = Path.GetFullPath(markdownOutput),
                AssemblyPaths = assemblies
            };
        }
    }

    private sealed class KnowledgeReport
    {
        public DateTimeOffset GeneratedAtUtc { get; init; }
        public required Dictionary<string, string[]> Categories { get; init; }
        public required List<AssemblyIndex> Assemblies { get; init; }
    }

    private sealed class AssemblyIndex
    {
        public required string Name { get; init; }
        public string? Version { get; init; }
        public required string FileName { get; init; }
        public required string Sha256 { get; init; }
        public long SizeBytes { get; init; }
        public required List<TypeIndex> Types { get; init; }
    }

    private sealed class TypeIndex
    {
        public required string FullName { get; init; }
        public required string BaseType { get; init; }
        public required string Modifiers { get; init; }
        public required List<string> Categories { get; init; }
        public required List<MemberIndex> Methods { get; init; }
        public required List<MemberIndex> Fields { get; init; }
    }

    private sealed class MemberIndex
    {
        public required string Name { get; init; }
        public required string Kind { get; init; }
        public required string Modifiers { get; init; }
        public int ParameterCount { get; init; }
        public int GenericArity { get; init; }
    }
}
