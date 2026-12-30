Imports System.Runtime.InteropServices

Friend Module Utilitaires

    <StructLayout(LayoutKind.Sequential, CharSet:=CharSet.Ansi, Pack:=1)>
    Public Structure Enregistrement
        <MarshalAs(UnmanagedType.ByValTStr, SizeConst:=20)>
        Public Nom As String

        <MarshalAs(UnmanagedType.ByValTStr, SizeConst:=3)>
        Public Age As String

        <MarshalAs(UnmanagedType.ByValTStr, SizeConst:=5)>
        Public Code As String
    End Structure

    Public Function BytesToStructure(Of T)(data() As Byte) As T
        Dim handle = GCHandle.Alloc(data, GCHandleType.Pinned)
        Try
            Return CType(Marshal.PtrToStructure(handle.AddrOfPinnedObject(), GetType(T)), T)
        Finally
            handle.Free()
        End Try
    End Function

End Module