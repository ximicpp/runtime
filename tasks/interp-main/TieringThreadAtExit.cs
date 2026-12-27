// Shows with the plain JIT that the runtime's ordinary tiering thread can call into corerun while the process ends.
//
// Run it with DOTNET_TieredPGO=0 and nothing else (no interpreter setting). Exit code 100 = right.
// Every method Hot<n> calls Cold<n> on a path that never runs. Its first compilation keeps the call, the optimized one on the
// ".NET Tiered JIT" thread inlines Cold<n>, resolves its type and so loads one more assembly each time. The runtime asks
// corerun for the path of each of them (resolve_assembly_to_path, which allocates and frees a std::string in corerun.exe).
// All methods reach the call count in the last round, then Main returns at once: the tiering thread goes on while corerun
// leaves its main function and the C runtime of corerun.exe ends.
// Arguments: [busy ms between the last call and the return of Main, default 0] [number of methods, default all]
using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;

public static unsafe class TieringThreadAtExit
{
    public static bool s_never;
    public static object s_result;

    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold0() => typeof(global::System.CodeDom.CodeBinaryOperatorType); // System.CodeDom
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot0() => s_never ? Cold0() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold1() => typeof(global::System.Collections.Concurrent.EnumerablePartitionerOptions); // System.Collections.Concurrent
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot1() => s_never ? Cold1() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold2() => typeof(global::System.Collections.Frozen.FrozenDictionary); // System.Collections.Immutable
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot2() => s_never ? Cold2() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold3() => typeof(global::System.Collections.CaseInsensitiveComparer); // System.Collections.NonGeneric
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot3() => s_never ? Cold3() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold4() => typeof(global::System.Collections.Specialized.BitVector32); // System.Collections.Specialized
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot4() => s_never ? Cold4() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold5() => typeof(global::System.Collections.StructuralComparisons); // System.Collections
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot5() => s_never ? Cold5() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold6() => typeof(global::System.ComponentModel.DataAnnotations.DataType); // System.ComponentModel.Annotations
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot6() => s_never ? Cold6() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold7() => typeof(global::System.ComponentModel.Composition.Registration.ExportBuilder); // System.ComponentModel.Composition.Registration
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot7() => s_never ? Cold7() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold8() => typeof(global::System.ComponentModel.Composition.CreationPolicy); // System.ComponentModel.Composition
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot8() => s_never ? Cold8() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold9() => typeof(global::System.ComponentModel.AsyncCompletedEventArgs); // System.ComponentModel.EventBasedAsync
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot9() => s_never ? Cold9() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold10() => typeof(global::System.ComponentModel.DesignerSerializationVisibility); // System.ComponentModel.Primitives
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot10() => s_never ? Cold10() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold11() => typeof(global::System.ComponentModel.BindableSupport); // System.ComponentModel.TypeConverter
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot11() => s_never ? Cold11() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold12() => typeof(global::System.ComponentModel.CancelEventArgs); // System.ComponentModel
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot12() => s_never ? Cold12() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold13() => typeof(global::System.Composition.Convention.AttributedModelProvider); // System.Composition.AttributedModel
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot13() => s_never ? Cold13() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold14() => typeof(global::System.Composition.Convention.ConventionBuilder); // System.Composition.Convention
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot14() => s_never ? Cold14() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold15() => typeof(global::System.Composition.Hosting.CompositionHost); // System.Composition.Hosting
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot15() => s_never ? Cold15() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold16() => typeof(global::System.Composition.CompositionContext); // System.Composition.Runtime
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot16() => s_never ? Cold16() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold17() => typeof(global::System.Composition.CompositionContextExtensions); // System.Composition.TypedParts
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot17() => s_never ? Cold17() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold18() => typeof(global::System.Configuration.ConfigurationAllowDefinition); // System.Configuration.ConfigurationManager
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot18() => s_never ? Cold18() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold19() => typeof(global::System.Data.AcceptRejectRule); // System.Data.Common
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot19() => s_never ? Cold19() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold20() => typeof(global::System.Data.Odbc.OdbcType); // System.Data.Odbc
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot20() => s_never ? Cold20() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold21() => typeof(global::System.Data.OleDb.OleDbLiteral); // System.Data.OleDb
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot21() => s_never ? Cold21() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold22() => typeof(global::System.Diagnostics.ActivityChangedEventArgs); // System.Diagnostics.DiagnosticSource
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot22() => s_never ? Cold22() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold23() => typeof(global::System.Diagnostics.EventLogEntryType); // System.Diagnostics.EventLog
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot23() => s_never ? Cold23() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold24() => typeof(global::System.Diagnostics.FileVersionInfo); // System.Diagnostics.FileVersionInfo
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot24() => s_never ? Cold24() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold25() => typeof(global::System.Diagnostics.CounterSample); // System.Diagnostics.PerformanceCounter
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot25() => s_never ? Cold25() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold26() => typeof(global::System.Diagnostics.ProcessOutputLine); // System.Diagnostics.Process
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot26() => s_never ? Cold26() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold27() => typeof(global::System.Diagnostics.SymbolStore.SymAddressKind); // System.Diagnostics.StackTrace
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot27() => s_never ? Cold27() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold28() => typeof(global::System.Diagnostics.ConsoleTraceListener); // System.Diagnostics.TextWriterTraceListener
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot28() => s_never ? Cold28() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold29() => typeof(global::System.Diagnostics.SourceLevels); // System.Diagnostics.TraceSource
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot29() => s_never ? Cold29() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold30() => typeof(global::System.DirectoryServices.AccountManagement.ContextOptions); // System.DirectoryServices.AccountManagement
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot30() => s_never ? Cold30() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold31() => typeof(global::System.DirectoryServices.Protocols.AuthType); // System.DirectoryServices.Protocols
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot31() => s_never ? Cold31() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold32() => typeof(global::System.DirectoryServices.ActiveDirectory.ActiveDirectoryRole); // System.DirectoryServices
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot32() => s_never ? Cold32() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold33() => typeof(global::System.Drawing.Color); // System.Drawing.Primitives
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot33() => s_never ? Cold33() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold34() => typeof(global::System.Formats.Asn1.Asn1Tag); // System.Formats.Asn1
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot34() => s_never ? Cold34() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold35() => typeof(global::System.Formats.Cbor.CborConformanceMode); // System.Formats.Cbor
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot35() => s_never ? Cold35() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold36() => typeof(global::System.Formats.Nrbf.SerializationRecordId); // System.Formats.Nrbf
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot36() => s_never ? Cold36() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold37() => typeof(global::System.Formats.Tar.TarEntryFormat); // System.Formats.Tar
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot37() => s_never ? Cold37() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold38() => typeof(global::System.IO.Compression.BrotliDecoder); // System.IO.Compression.Brotli
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot38() => s_never ? Cold38() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold39() => typeof(global::System.IO.Compression.ZipExtractionOptions); // System.IO.Compression.ZipFile
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot39() => s_never ? Cold39() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold40() => typeof(global::System.IO.Compression.CompressionLevel); // System.IO.Compression
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot40() => s_never ? Cold40() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold41() => typeof(global::System.Security.AccessControl.FileSystemRights); // System.IO.FileSystem.AccessControl
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot41() => s_never ? Cold41() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold42() => typeof(global::System.IO.DriveType); // System.IO.FileSystem.DriveInfo
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot42() => s_never ? Cold42() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold43() => typeof(global::System.IO.NotifyFilters); // System.IO.FileSystem.Watcher
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot43() => s_never ? Cold43() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold44() => typeof(global::System.IO.Hashing.Adler32); // System.IO.Hashing
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot44() => s_never ? Cold44() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold45() => typeof(global::System.IO.IsolatedStorage.IsolatedStorageScope); // System.IO.IsolatedStorage
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot45() => s_never ? Cold45() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold46() => typeof(global::System.IO.MemoryMappedFiles.MemoryMappedFileAccess); // System.IO.MemoryMappedFiles
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot46() => s_never ? Cold46() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold47() => typeof(global::System.IO.Packaging.CompressionOption); // System.IO.Packaging
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot47() => s_never ? Cold47() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold48() => typeof(global::System.IO.Pipelines.FlushResult); // System.IO.Pipelines
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot48() => s_never ? Cold48() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold49() => typeof(global::System.IO.Pipes.AnonymousPipeServerStreamAcl); // System.IO.Pipes.AccessControl
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot49() => s_never ? Cold49() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold50() => typeof(global::System.IO.Pipes.PipeAccessRights); // System.IO.Pipes
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot50() => s_never ? Cold50() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold51() => typeof(global::System.IO.Ports.Handshake); // System.IO.Ports
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot51() => s_never ? Cold51() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold52() => typeof(global::System.Linq.AsyncEnumerable); // System.Linq.AsyncEnumerable
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot52() => s_never ? Cold52() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold53() => typeof(global::System.Linq.Expressions.ExpressionType); // System.Linq.Expressions
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot53() => s_never ? Cold53() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold54() => typeof(global::System.Linq.ParallelExecutionMode); // System.Linq.Parallel
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot54() => s_never ? Cold54() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold55() => typeof(global::System.Linq.EnumerableExecutor); // System.Linq.Queryable
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot55() => s_never ? Cold55() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold56() => typeof(global::System.Linq.Enumerable); // System.Linq
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot56() => s_never ? Cold56() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold57() => typeof(global::System.Management.AuthenticationLevel); // System.Management
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot57() => s_never ? Cold57() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold58() => typeof(global::System.BinaryData); // System.Memory.Data
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot58() => s_never ? Cold58() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold59() => typeof(global::System.SequencePosition); // System.Memory
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot59() => s_never ? Cold59() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold60() => typeof(global::System.Net.Http.Json.HttpClientJsonExtensions); // System.Net.Http.Json
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot60() => s_never ? Cold60() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold61() => typeof(global::System.Net.Http.CookieUsePolicy); // System.Net.Http.WinHttpHandler
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot61() => s_never ? Cold61() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold62() => typeof(global::System.Net.Http.ClientCertificateOption); // System.Net.Http
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot62() => s_never ? Cold62() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold63() => typeof(global::System.Net.AuthenticationSchemeSelector); // System.Net.HttpListener
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot63() => s_never ? Cold63() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold64() => typeof(global::System.Net.Mail.DeliveryNotificationOptions); // System.Net.Mail
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot64() => s_never ? Cold64() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold65() => typeof(global::System.Net.AddressRecord); // System.Net.NameResolution
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot65() => s_never ? Cold65() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold66() => typeof(global::System.Net.NetworkInformation.DuplicateAddressDetectionState); // System.Net.NetworkInformation
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot66() => s_never ? Cold66() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold67() => typeof(global::System.Net.NetworkInformation.IPStatus); // System.Net.Ping
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot67() => s_never ? Cold67() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold68() => typeof(global::System.Net.AuthenticationSchemes); // System.Net.Primitives
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot68() => s_never ? Cold68() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold69() => typeof(global::System.Net.Quic.QuicAbortDirection); // System.Net.Quic
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot69() => s_never ? Cold69() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold70() => typeof(global::System.Net.Cache.HttpCacheAgeControl); // System.Net.Requests
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot70() => s_never ? Cold70() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold71() => typeof(global::System.Net.Security.EncryptionPolicy); // System.Net.Security
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot71() => s_never ? Cold71() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold72() => typeof(global::System.Net.ServerSentEvents.SseFormatter); // System.Net.ServerSentEvents
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot72() => s_never ? Cold72() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold73() => typeof(global::System.Net.Sockets.ConnectAlgorithm); // System.Net.Sockets
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot73() => s_never ? Cold73() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold74() => typeof(global::System.Net.DownloadDataCompletedEventArgs); // System.Net.WebClient
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot74() => s_never ? Cold74() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold75() => typeof(global::System.Net.HttpRequestHeader); // System.Net.WebHeaderCollection
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot75() => s_never ? Cold75() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold76() => typeof(global::System.Net.WebProxy); // System.Net.WebProxy
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot76() => s_never ? Cold76() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold77() => typeof(global::System.Net.WebSockets.ClientWebSocket); // System.Net.WebSockets.Client
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot77() => s_never ? Cold77() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold78() => typeof(global::System.Net.WebSockets.ValueWebSocketReceiveResult); // System.Net.WebSockets
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot78() => s_never ? Cold78() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold79() => typeof(global::System.Buffers.NIndex); // System.Numerics.Tensors
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot79() => s_never ? Cold79() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold80() => typeof(global::System.Collections.Specialized.NotifyCollectionChangedAction); // System.ObjectModel
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot80() => s_never ? Cold80() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold81() => typeof(global::System.Reflection.Context.CustomReflectionContext); // System.Reflection.Context
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot81() => s_never ? Cold81() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold82() => typeof(global::System.Reflection.DispatchProxy); // System.Reflection.DispatchProxy
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot82() => s_never ? Cold82() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold83() => typeof(global::System.Reflection.Emit.PersistedAssemblyBuilder); // System.Reflection.Emit
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot83() => s_never ? Cold83() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold84() => typeof(global::System.Reflection.AssemblyFlags); // System.Reflection.Metadata
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot84() => s_never ? Cold84() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold85() => typeof(global::System.Reflection.MetadataAssemblyResolver); // System.Reflection.MetadataLoadContext
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot85() => s_never ? Cold85() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold86() => typeof(global::System.Reflection.AssemblyExtensions); // System.Reflection.TypeExtensions
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot86() => s_never ? Cold86() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold87() => typeof(global::System.Resources.Extensions.DeserializingResourceReader); // System.Resources.Extensions
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot87() => s_never ? Cold87() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold88() => typeof(global::System.Resources.ResourceWriter); // System.Resources.Writer
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot88() => s_never ? Cold88() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold89() => typeof(global::System.Runtime.Caching.CacheEntryRemovedReason); // System.Runtime.Caching
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot89() => s_never ? Cold89() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold90() => typeof(global::System.Runtime.CompilerServices.CompilerMarshalOverride); // System.Runtime.CompilerServices.VisualC
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot90() => s_never ? Cold90() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold91() => typeof(global::System.Runtime.InteropServices.JavaScript.JSMarshalerArgument); // System.Runtime.InteropServices.JavaScript
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot91() => s_never ? Cold91() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold92() => typeof(global::System.Runtime.InteropServices.AssemblyRegistrationFlags); // System.Runtime.InteropServices
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot92() => s_never ? Cold92() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold93() => typeof(global::System.Numerics.BigInteger); // System.Runtime.Numerics
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot93() => s_never ? Cold93() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold94() => typeof(global::System.Runtime.Serialization.Formatters.FormatterAssemblyStyle); // System.Runtime.Serialization.Formatters
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot94() => s_never ? Cold94() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold95() => typeof(global::System.Runtime.Serialization.CollectionDataContractAttribute); // System.Runtime.Serialization.Primitives
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot95() => s_never ? Cold95() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold96() => typeof(global::System.Runtime.Serialization.ImportOptions); // System.Runtime.Serialization.Schema
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot96() => s_never ? Cold96() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold97() => typeof(global::System.Security.AccessControl.AccessControlActions); // System.Security.AccessControl
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot97() => s_never ? Cold97() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold98() => typeof(global::System.Security.Claims.Claim); // System.Security.Claims
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot98() => s_never ? Cold98() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold99() => typeof(global::System.Security.Cryptography.Cose.CoseHeaderLabel); // System.Security.Cryptography.Cose
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot99() => s_never ? Cold99() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold100() => typeof(global::System.Security.Cryptography.Pkcs.Pkcs12ConfidentialityMode); // System.Security.Cryptography.Pkcs
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot100() => s_never ? Cold100() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold101() => typeof(global::System.Security.Cryptography.DataProtectionScope); // System.Security.Cryptography.ProtectedData
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot101() => s_never ? Cold101() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold102() => typeof(global::System.Security.Cryptography.Xml.CipherData); // System.Security.Cryptography.Xml
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot102() => s_never ? Cold102() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold103() => typeof(global::System.Security.Cryptography.CipherMode); // System.Security.Cryptography
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot103() => s_never ? Cold103() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold104() => typeof(global::System.Diagnostics.EventLogPermissionAccess); // System.Security.Permissions
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot104() => s_never ? Cold104() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold105() => typeof(global::System.Security.Principal.TokenAccessLevels); // System.Security.Principal.Windows
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot105() => s_never ? Cold105() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold106() => typeof(global::System.ServiceModel.Syndication.TextSyndicationContentKind); // System.ServiceModel.Syndication
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot106() => s_never ? Cold106() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold107() => typeof(global::System.ServiceProcess.PowerBroadcastStatus); // System.ServiceProcess.ServiceController
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot107() => s_never ? Cold107() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold108() => typeof(global::System.Speech.AudioFormat.AudioBitsPerSample); // System.Speech
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot108() => s_never ? Cold108() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold109() => typeof(global::System.Text.CodePagesEncodingProvider); // System.Text.Encoding.CodePages
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot109() => s_never ? Cold109() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold110() => typeof(global::System.Text.Encodings.Web.HtmlEncoder); // System.Text.Encodings.Web
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot110() => s_never ? Cold110() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold111() => typeof(global::System.Text.Json.JsonCommentHandling); // System.Text.Json
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot111() => s_never ? Cold111() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold112() => typeof(global::System.Text.RegularExpressions.RegexOptions); // System.Text.RegularExpressions
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot112() => s_never ? Cold112() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold113() => typeof(global::System.Security.AccessControl.EventWaitHandleRights); // System.Threading.AccessControl
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot113() => s_never ? Cold113() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold114() => typeof(global::System.Threading.Channels.BoundedChannelFullMode); // System.Threading.Channels
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot114() => s_never ? Cold114() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold115() => typeof(global::System.Threading.RateLimiting.QueueProcessingOrder); // System.Threading.RateLimiting
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot115() => s_never ? Cold115() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold116() => typeof(global::System.Threading.Tasks.Dataflow.DataflowMessageHeader); // System.Threading.Tasks.Dataflow
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot116() => s_never ? Cold116() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold117() => typeof(global::System.Threading.Tasks.ParallelLoopResult); // System.Threading.Tasks.Parallel
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot117() => s_never ? Cold117() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold118() => typeof(global::System.Transactions.DependentCloneOption); // System.Transactions.Local
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot118() => s_never ? Cold118() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold119() => typeof(global::System.Web.HttpUtility); // System.Web.HttpUtility
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot119() => s_never ? Cold119() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold120() => typeof(global::System.Security.Cryptography.X509Certificates.X509SelectionFlag); // System.Windows.Extensions
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot120() => s_never ? Cold120() : null;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static object Cold121() => typeof(global::System.Xml.XPath.XDocumentExtensions); // System.Xml.XPath.XDocument
    [MethodImpl(MethodImplOptions.NoInlining)] static object Hot121() => s_never ? Cold121() : null;

    static readonly delegate*<object>[] s_hot =
    {
        &Hot0,
        &Hot1,
        &Hot2,
        &Hot3,
        &Hot4,
        &Hot5,
        &Hot6,
        &Hot7,
        &Hot8,
        &Hot9,
        &Hot10,
        &Hot11,
        &Hot12,
        &Hot13,
        &Hot14,
        &Hot15,
        &Hot16,
        &Hot17,
        &Hot18,
        &Hot19,
        &Hot20,
        &Hot21,
        &Hot22,
        &Hot23,
        &Hot24,
        &Hot25,
        &Hot26,
        &Hot27,
        &Hot28,
        &Hot29,
        &Hot30,
        &Hot31,
        &Hot32,
        &Hot33,
        &Hot34,
        &Hot35,
        &Hot36,
        &Hot37,
        &Hot38,
        &Hot39,
        &Hot40,
        &Hot41,
        &Hot42,
        &Hot43,
        &Hot44,
        &Hot45,
        &Hot46,
        &Hot47,
        &Hot48,
        &Hot49,
        &Hot50,
        &Hot51,
        &Hot52,
        &Hot53,
        &Hot54,
        &Hot55,
        &Hot56,
        &Hot57,
        &Hot58,
        &Hot59,
        &Hot60,
        &Hot61,
        &Hot62,
        &Hot63,
        &Hot64,
        &Hot65,
        &Hot66,
        &Hot67,
        &Hot68,
        &Hot69,
        &Hot70,
        &Hot71,
        &Hot72,
        &Hot73,
        &Hot74,
        &Hot75,
        &Hot76,
        &Hot77,
        &Hot78,
        &Hot79,
        &Hot80,
        &Hot81,
        &Hot82,
        &Hot83,
        &Hot84,
        &Hot85,
        &Hot86,
        &Hot87,
        &Hot88,
        &Hot89,
        &Hot90,
        &Hot91,
        &Hot92,
        &Hot93,
        &Hot94,
        &Hot95,
        &Hot96,
        &Hot97,
        &Hot98,
        &Hot99,
        &Hot100,
        &Hot101,
        &Hot102,
        &Hot103,
        &Hot104,
        &Hot105,
        &Hot106,
        &Hot107,
        &Hot108,
        &Hot109,
        &Hot110,
        &Hot111,
        &Hot112,
        &Hot113,
        &Hot114,
        &Hot115,
        &Hot116,
        &Hot117,
        &Hot118,
        &Hot119,
        &Hot120,
        &Hot121,
    };

    public static int Main(string[] args)
    {
        int busyMs = args.Length > 0 ? int.Parse(args[0]) : 0;
        int count = args.Length > 1 ? Math.Min(int.Parse(args[1]), s_hot.Length) : s_hot.Length;
        delegate*<object>[] hot = s_hot;

        Call(hot, count, 2);  // first compilation of every method
        Thread.Sleep(400);    // the runtime starts to count calls 100 ms after the last new method
        Call(hot, count, 30); // the 30th call puts a method into the queue of the tiering thread

        long end = Stopwatch.GetTimestamp() + busyMs * Stopwatch.Frequency / 1000;
        while (busyMs > 0 && Stopwatch.GetTimestamp() < end) { }
        return s_result == null ? 100 : 1;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Call(delegate*<object>[] hot, int count, int rounds)
    {
        for (int round = 0; round < rounds; round++)
            for (int i = 0; i < count; i++)
                s_result = hot[i]();
    }
}
