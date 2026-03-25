using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security;

namespace Shipstone.MediatorTest.Mocks;

internal sealed class MockAssembly : Assembly
{
    internal Func<Type[]> _getTypesFunc;

    [Obsolete]
    public sealed override String? CodeBase =>
        throw new NotImplementedException();

    public sealed override IEnumerable<CustomAttributeData> CustomAttributes =>
        throw new NotImplementedException();

    public sealed override IEnumerable<TypeInfo> DefinedTypes =>
        throw new NotImplementedException();

    public sealed override MethodInfo? EntryPoint =>
        throw new NotImplementedException();

    [Obsolete]
    public sealed override String EscapedCodeBase =>
        throw new NotImplementedException();

    public sealed override IEnumerable<Type> ExportedTypes =>
        throw new NotImplementedException();

    public sealed override String? FullName =>
        throw new NotImplementedException();

    [Obsolete]
    public sealed override bool GlobalAssemblyCache =>
        throw new NotImplementedException();

    public sealed override long HostContext =>
        throw new NotImplementedException();

    public sealed override String ImageRuntimeVersion =>
        throw new NotImplementedException();

    public sealed override bool IsCollectible =>
        throw new NotImplementedException();

    public sealed override bool IsDynamic =>
        throw new NotImplementedException();

    public sealed override String Location =>
        throw new NotImplementedException();

    public sealed override Module ManifestModule =>
        throw new NotImplementedException();

    public sealed override IEnumerable<Module> Modules =>
        throw new NotImplementedException();

    public sealed override bool ReflectionOnly =>
        throw new NotImplementedException();

    public sealed override SecurityRuleSet SecurityRuleSet =>
        throw new NotImplementedException();

    public override event ModuleResolveEventHandler? ModuleResolve
    {
        add => throw new NotImplementedException();
        remove => throw new NotImplementedException();
    }

    internal MockAssembly() =>
        this._getTypesFunc = () => throw new NotImplementedException();

    public sealed override Object? CreateInstance(
        String typeName,
        bool ignoreCase,
        BindingFlags bindingAttr,
        Binder? binder,
        Object[]? args,
        CultureInfo? culture,
        Object[]? activationAttributes
    ) =>
        throw new NotImplementedException();

    public sealed override bool Equals(Object? o) =>
        throw new NotImplementedException();

    public sealed override Object[] GetCustomAttributes(bool inherit) =>
        throw new NotImplementedException();

    public sealed override Object[] GetCustomAttributes(
        Type attributeType,
        bool inherit
    ) =>
        throw new NotImplementedException();

    public sealed override IList<CustomAttributeData> GetCustomAttributesData() =>
        throw new NotImplementedException();

    public sealed override Type[] GetExportedTypes() =>
        throw new NotImplementedException();

    public sealed override FileStream? GetFile(String name) =>
        throw new NotImplementedException();

    public sealed override FileStream[] GetFiles() =>
        throw new NotImplementedException();

    public sealed override FileStream[] GetFiles(bool getResourceModules) =>
        throw new NotImplementedException();

    public sealed override Type[] GetForwardedTypes() =>
        throw new NotImplementedException();

    public sealed override int GetHashCode() =>
        throw new NotImplementedException();

    public sealed override Module[] GetLoadedModules(bool getResourceModules) =>
        throw new NotImplementedException();

    public sealed override ManifestResourceInfo? GetManifestResourceInfo(String resourceName) =>
        throw new NotImplementedException();

    public sealed override String[] GetManifestResourceNames() =>
        throw new NotImplementedException();

    public sealed override Stream? GetManifestResourceStream(String name) =>
        throw new NotImplementedException();

    public sealed override Stream? GetManifestResourceStream(
        Type type,
        String name
    ) =>
        throw new NotImplementedException();

    public sealed override Module? GetModule(String name) =>
        throw new NotImplementedException();

    public sealed override Module[] GetModules(bool getResourceModules) =>
        throw new NotImplementedException();

    public sealed override AssemblyName GetName() =>
        throw new NotImplementedException();

    public sealed override AssemblyName GetName(bool copiedName) =>
        throw new NotImplementedException();

    [Obsolete]
    public sealed override void GetObjectData(
        SerializationInfo info,
        StreamingContext context
    ) =>
        throw new NotImplementedException();

    public sealed override AssemblyName[] GetReferencedAssemblies() =>
        throw new NotImplementedException();

    public sealed override Assembly GetSatelliteAssembly(CultureInfo culture) =>
        throw new NotImplementedException();

    public sealed override Assembly GetSatelliteAssembly(
        CultureInfo culture,
        Version? version
    ) =>
        throw new NotImplementedException();

    public sealed override Type? GetType(String name) =>
        throw new NotImplementedException();

    public sealed override Type? GetType(String name, bool throwOnError) =>
        throw new NotImplementedException();

    public sealed override Type? GetType(
        String name,
        bool throwOnError,
        bool ignoreCase
    ) =>
        throw new NotImplementedException();

    public sealed override Type[] GetTypes() => this._getTypesFunc();

    public sealed override bool IsDefined(Type attributeType, bool inherit) =>
        throw new NotImplementedException();

    public sealed override Module LoadModule(
        String moduleName,
        byte[]? rawModule,
        byte[]? rawSymbolStore
    ) =>
        throw new NotImplementedException();

    public sealed override String ToString() =>
        throw new NotImplementedException();
}
