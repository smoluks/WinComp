using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace WinComp.helpers
{
    internal static class DriveHelper
    {
        private const uint IOCTL_STORAGE_QUERY_PROPERTY = 0x002D1400;
        private const int StorageDeviceSeekPenaltyProperty = 7;
        private const int PropertyStandardQuery = 0;
        private const uint FILE_SHARE_READ = 1;
        private const uint FILE_SHARE_WRITE = 2;
        private const uint OPEN_EXISTING = 3;

        [StructLayout(LayoutKind.Sequential)]
        private struct StoragePropertyQuery
        {
            public int PropertyId;
            public int QueryType;
            public byte AdditionalParameters;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct DeviceSeekPenaltyDescriptor
        {
            public uint Version;
            public uint Size;
            [MarshalAs(UnmanagedType.U1)]
            public bool IncursSeekPenalty;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern SafeFileHandle CreateFile(string fileName, uint desiredAccess, uint shareMode,
            IntPtr securityAttributes, uint creationDisposition, uint flags, IntPtr template);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool DeviceIoControl(SafeFileHandle device, uint ioControlCode,
            ref StoragePropertyQuery inBuffer, int inBufferSize,
            out DeviceSeekPenaltyDescriptor outBuffer, int outBufferSize,
            out int bytesReturned, IntPtr overlapped);

        /// <summary>
        /// True if any of the folders is on a drive with a seek penalty (a hard disk). Parallel reading makes such drives slower.
        /// Network folders and drives that can't be queried are treated as having no seek penalty.
        /// </summary>
        internal static bool AnyOnRotationalDrive(IEnumerable<string> folders)
        {
            var drives = folders
                .Select(x => Path.GetPathRoot(Path.GetFullPath(x)))
                .Where(x => !string.IsNullOrEmpty(x))
                .Distinct(StringComparer.OrdinalIgnoreCase);

            return drives.Any(x => HasSeekPenalty(x!));
        }

        private static bool HasSeekPenalty(string root)
        {
            // only local drive letters like "C:\"
            if (root.Length < 2 || root[1] != ':' || root.StartsWith(@"\\"))
                return false;

            try
            {
                using var handle = CreateFile($@"\\.\{root[0]}:", 0, FILE_SHARE_READ | FILE_SHARE_WRITE,
                    IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);
                if (handle.IsInvalid)
                    return false;

                var query = new StoragePropertyQuery
                {
                    PropertyId = StorageDeviceSeekPenaltyProperty,
                    QueryType = PropertyStandardQuery,
                };

                if (!DeviceIoControl(handle, IOCTL_STORAGE_QUERY_PROPERTY,
                        ref query, Marshal.SizeOf<StoragePropertyQuery>(),
                        out var descriptor, Marshal.SizeOf<DeviceSeekPenaltyDescriptor>(),
                        out _, IntPtr.Zero))
                    return false;

                return descriptor.IncursSeekPenalty;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
