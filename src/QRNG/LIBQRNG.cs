// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LIBQRNG.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   The imported external functions of the libqrng.dll. The declarations are taken from the sample code of
//   https://qrng.physik.hu-berlin.de/ and keep the naming of the native library.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace QRNG;

/// <summary>
/// The imported external functions of the libqrng.dll.
/// </summary>
public class QRNG
{
    /// <summary>
    /// The file name of the native library. Used by every import and by <see cref="CheckDLL"/>, so that the
    /// probe and the imports can not drift apart.
    /// </summary>
    private const string LibraryName = "libqrng.dll";

    /// <summary>
    /// The error strings of the native library. The return code of a function is the index into this array.
    /// </summary>
    public static readonly string[] qrng_error_strings =
    {
            "QRNG_SUCCESS",
            "QRNG_ERR_FAILED_TO_BASE_INIT",
            "QRNG_ERR_FAILED_TO_INIT_SOCK",
            "QRNG_ERR_FAILED_TO_INIT_SSL",
            "QRNG_ERR_FAILED_TO_CONNECT",
            "QRNG_ERR_SERVER_FAILED_TO_INIT_SSL",
            "QRNG_ERR_FAILED_SSL_HANDSHAKE",
            "QRNG_ERR_DURING_USER_AUTH",
            "QRNG_ERR_USER_CONNECTION_QUOTA_EXCEEDED",
            "QRNG_ERR_BAD_CREDENTIALS",
            "QRNG_ERR_NOT_CONNECTED",
            "QRNG_ERR_BAD_BYTES_COUNT",
            "QRNG_ERR_BAD_BUFFER_ADDRESS",
            "QRNG_ERR_PASSWORD_CHARLIST_TOO_LONG",
            "QRNG_ERR_READING_RANDOM_DATA_FAILED_ZERO",
            "QRNG_ERR_READING_RANDOM_DATA_FAILED_INCOMPLETE",
            "QRNG_ERR_READING_RANDOM_DATA_OVERFLOW",
            "QRNG_ERR_FAILED_TO_READ_WELCOMEMSG",
            "QRNG_ERR_FAILED_TO_READ_AUTH_REPLY",
            "QRNG_ERR_FAILED_TO_READ_USER_REPLY",
            "QRNG_ERR_FAILED_TO_READ_PASS_REPLY",
            "QRNG_ERR_FAILED_TO_SEND_COMMAND"
        };

    /// <summary>
    /// A value indicating whether the native library was loaded successfully or not.
    /// </summary>
    private bool qrngDllLoaded;

    /// <summary>
    /// Checks whether the native library can be loaded. The library stays loaded on success, the imports below
    /// reuse it instead of loading it a second time.
    /// </summary>
    /// <returns><c>true</c> if the native library is available, <c>false</c> otherwise.</returns>
    public bool CheckDLL()
    {
        if (this.qrngDllLoaded)
        {
            return true;
        }

        this.qrngDllLoaded = NativeLibrary.TryLoad(LibraryName, out _);
        return this.qrngDllLoaded;
    }

    //{+// All library functions (except disconnect()) return 0 (= QRNG_SUCCESS) if }
    //{-the command succeeded, otherwise an error taken from enum _qrng_error. }
    //{=Use the qrng_error_strings array to output the error code as a string. }

    //{+// connect to QRNG service first, by default no ssl will be used*/ }

    /// <summary>
    /// Connects to the QRNG service without SSL.
    /// </summary>
    /// <param name="username">The user name.</param>
    /// <param name="password">The password.</param>
    /// <returns>0 on success, an error code otherwise.</returns>
    [DllImport(LibraryName)]
    public static extern Int32 qrng_connect(StringBuilder username,
        StringBuilder password);

    /// <summary>
    /// Connects to the QRNG service with SSL.
    /// </summary>
    /// <param name="username">The user name.</param>
    /// <param name="password">The password.</param>
    /// <returns>0 on success, an error code otherwise.</returns>
    [DllImport(LibraryName)]
    public static extern Int32 qrng_connect_SSL(StringBuilder username,
        StringBuilder password);

    //{+// read bytes / double(s) / int(s) (requires an established connection) }
    //{-make sure your program allocated the value / array beforehand }
    //{=if connected via SSL, the data will be also encrypted }

    /// <summary>
    /// Reads random bytes into an already allocated array.
    /// </summary>
    /// <param name="byte_array">The first element of the target array.</param>
    /// <param name="byte_array_size">The number of bytes to read.</param>
    /// <param name="actual_bytes_rcvd">The number of bytes that were actually received.</param>
    /// <returns>0 on success, an error code otherwise.</returns>
    [DllImport(LibraryName)]
    public static extern Int32 qrng_get_byte_array(ref Byte byte_array,
        Int32 byte_array_size,
        ref Int32 actual_bytes_rcvd);

    //{+// returns double value(s) within range [0, 1)*/ }

    /// <summary>
    /// Reads a single random double value within the range [0, 1).
    /// </summary>
    /// <param name="value">The received value.</param>
    /// <returns>0 on success, an error code otherwise.</returns>
    [DllImport(LibraryName)]
    public static extern Int32 qrng_get_double(ref Double value);

    /// <summary>
    /// Reads random double values within the range [0, 1) into an already allocated array.
    /// </summary>
    /// <param name="double_array">The first element of the target array.</param>
    /// <param name="double_array_size">The number of values to read.</param>
    /// <param name="actual_doubles_rcvd">The number of values that were actually received.</param>
    /// <returns>0 on success, an error code otherwise.</returns>
    [DllImport(LibraryName)]
    public static extern Int32 qrng_get_double_array(ref Double double_array,
        Int32 double_array_size,
        ref Int32 actual_doubles_rcvd);

    //{+// returns integer value(s)*/ }

    /// <summary>
    /// Reads a single random integer value.
    /// </summary>
    /// <param name="value">The received value.</param>
    /// <returns>0 on success, an error code otherwise.</returns>
    [DllImport(LibraryName)]
    public static extern Int32 qrng_get_int(ref Int32 value);

    /// <summary>
    /// Reads random integer values into an already allocated array.
    /// </summary>
    /// <param name="int_array">The first element of the target array.</param>
    /// <param name="int_array_size">The number of values to read.</param>
    /// <param name="actual_ints_rcvd">The number of values that were actually received.</param>
    /// <returns>0 on success, an error code otherwise.</returns>
    [DllImport(LibraryName)]
    public static extern Int32 qrng_get_int_array(ref Int32 int_array,
        Int32 int_array_size,
        ref Int32 actual_ints_rcvd);

    //{+// this function will return a random string containing the characters a-zA-Z0-9 }
    //{=of length password_length terminated by a null character }

    /// <summary>
    /// Generates a random password out of the given characters.
    /// </summary>
    /// <param name="tobeused_password_chars">The characters the password may consist of.</param>
    /// <param name="generated_password">The buffer that receives the generated password.</param>
    /// <param name="password_length">The length of the password to generate.</param>
    /// <returns>0 on success, an error code otherwise.</returns>
    [DllImport(LibraryName)]
    public static extern Int32 qrng_generate_password(StringBuilder tobeused_password_chars,
        StringBuilder generated_password,
        Int32 password_length);

    //{+// here are some handy one-liner functions which automatically a) connect to the QRNG service, }
    //{-b) retrieve the requested data and c) disconnect again. }
    //{-You can use them, if you retrieve data only once in a while. }
    //{=(By default no SSL will be used.) }

    /// <summary>
    /// Connects without SSL, reads random bytes and disconnects again.
    /// </summary>
    /// <param name="username">The user name.</param>
    /// <param name="password">The password.</param>
    /// <param name="byte_array">The first element of the target array.</param>
    /// <param name="byte_array_size">The number of bytes to read.</param>
    /// <param name="actual_bytes_rcvd">The number of bytes that were actually received.</param>
    /// <returns>0 on success, an error code otherwise.</returns>
    [DllImport(LibraryName)]
    public static extern Int32 qrng_connect_and_get_byte_array(StringBuilder username,
        StringBuilder password,
        ref Byte byte_array,
        Int32 byte_array_size,
        ref Int32 actual_bytes_rcvd);

    /// <summary>
    /// Connects with SSL, reads random bytes and disconnects again.
    /// </summary>
    /// <param name="username">The user name.</param>
    /// <param name="password">The password.</param>
    /// <param name="byte_array">The first element of the target array.</param>
    /// <param name="byte_array_size">The number of bytes to read.</param>
    /// <param name="actual_bytes_rcvd">The number of bytes that were actually received.</param>
    /// <returns>0 on success, an error code otherwise.</returns>
    [DllImport(LibraryName)]
    public static extern Int32 qrng_connect_and_get_byte_array_SSL(StringBuilder username,
        StringBuilder password,
        ref Byte byte_array,
        Int32 byte_array_size,
        ref Int32 actual_bytes_rcvd);

    /// <summary>
    /// Connects without SSL, reads random double values and disconnects again.
    /// </summary>
    /// <param name="username">The user name.</param>
    /// <param name="password">The password.</param>
    /// <param name="double_array">The first element of the target array.</param>
    /// <param name="double_array_size">The number of values to read.</param>
    /// <param name="actual_doubles_rcvd">The number of values that were actually received.</param>
    /// <returns>0 on success, an error code otherwise.</returns>
    [DllImport(LibraryName)]
    public static extern Int32 qrng_connect_and_get_double_array(StringBuilder username,
        StringBuilder password,
        ref Double double_array,
        Int32 double_array_size,
        ref Int32 actual_doubles_rcvd);

    /// <summary>
    /// Connects with SSL, reads random double values and disconnects again.
    /// </summary>
    /// <param name="username">The user name.</param>
    /// <param name="password">The password.</param>
    /// <param name="double_array">The first element of the target array.</param>
    /// <param name="double_array_size">The number of values to read.</param>
    /// <param name="actual_doubles_rcvd">The number of values that were actually received.</param>
    /// <returns>0 on success, an error code otherwise.</returns>
    [DllImport(LibraryName)]
    public static extern Int32 qrng_connect_and_get_double_array_SSL(StringBuilder username,
        StringBuilder password,
        ref Double double_array,
        Int32 double_array_size,
        ref Int32 actual_doubles_rcvd);

    /// <summary>
    /// Connects without SSL, reads random integer values and disconnects again.
    /// </summary>
    /// <param name="username">The user name.</param>
    /// <param name="password">The password.</param>
    /// <param name="int_array">The first element of the target array.</param>
    /// <param name="int_array_size">The number of values to read.</param>
    /// <param name="actual_ints_rcvd">The number of values that were actually received.</param>
    /// <returns>0 on success, an error code otherwise.</returns>
    [DllImport(LibraryName)]
    public static extern Int32 qrng_connect_and_get_int_array(StringBuilder username,
        StringBuilder password,
        ref Int32 int_array,
        Int32 int_array_size,
        ref Int32 actual_ints_rcvd);

    /// <summary>
    /// Connects with SSL, reads random integer values and disconnects again.
    /// </summary>
    /// <param name="username">The user name.</param>
    /// <param name="password">The password.</param>
    /// <param name="int_array">The first element of the target array.</param>
    /// <param name="int_array_size">The number of values to read.</param>
    /// <param name="actual_ints_rcvd">The number of values that were actually received.</param>
    /// <returns>0 on success, an error code otherwise.</returns>
    [DllImport(LibraryName)]
    public static extern Int32 qrng_connect_and_get_int_array_SSL(StringBuilder username,
        StringBuilder password,
        ref Int32 int_array,
        Int32 int_array_size,
        ref Int32 actual_ints_rcvd);

    /// <summary>
    /// Connects without SSL, reads a single random double value and disconnects again.
    /// </summary>
    /// <param name="username">The user name.</param>
    /// <param name="password">The password.</param>
    /// <param name="value">The received value.</param>
    /// <returns>0 on success, an error code otherwise.</returns>
    [DllImport(LibraryName)]
    public static extern Int32 qrng_connect_and_get_double(StringBuilder username,
        StringBuilder password,
        ref Double value);

    /// <summary>
    /// Connects with SSL, reads a single random double value and disconnects again.
    /// </summary>
    /// <param name="username">The user name.</param>
    /// <param name="password">The password.</param>
    /// <param name="value">The received value.</param>
    /// <returns>0 on success, an error code otherwise.</returns>
    [DllImport(LibraryName)]
    public static extern Int32 qrng_connect_and_get_double_SSL(StringBuilder username,
        StringBuilder password,
        ref Double value);

    /// <summary>
    /// Connects without SSL, reads a single random integer value and disconnects again.
    /// </summary>
    /// <param name="username">The user name.</param>
    /// <param name="password">The password.</param>
    /// <param name="value">The received value.</param>
    /// <returns>0 on success, an error code otherwise.</returns>
    [DllImport(LibraryName)]
    public static extern Int32 qrng_connect_and_get_int(StringBuilder username,
        StringBuilder password,
        ref Int32 value);

    /// <summary>
    /// Connects with SSL, reads a single random integer value and disconnects again.
    /// </summary>
    /// <param name="username">The user name.</param>
    /// <param name="password">The password.</param>
    /// <param name="value">The received value.</param>
    /// <returns>0 on success, an error code otherwise.</returns>
    [DllImport(LibraryName)]
    public static extern Int32 qrng_connect_and_get_int_SSL(StringBuilder username,
        StringBuilder password,
        ref Int32 value);

    //{+// disconnect*/ }

    /// <summary>
    /// Disconnects from the QRNG service.
    /// </summary>
    /// <returns>The return value of the native function, it is not an error code of
    /// <see cref="qrng_error_strings"/>.</returns>
    [DllImport(LibraryName)]
    public static extern Int32 qrng_disconnect();
}
