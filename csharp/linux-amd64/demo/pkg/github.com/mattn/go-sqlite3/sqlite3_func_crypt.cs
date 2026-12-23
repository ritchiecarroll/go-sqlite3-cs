// Copyright (C) 2018 G.J.R. Timmer <gjr.timmer@gmail.com>.
//
// Use of this source code is governed by an MIT-style
// license that can be found in the LICENSE file.

namespace go.github.com.mattn.go_sqlite3;

using sha1 = crypto.sha1_package;
using sha256 = crypto.sha256_package;
using sha512 = crypto.sha512_package;
using C = sqlite3ꓸC_package;
using crypto;

partial class sqlite3_package {

public static slice<byte> CryptEncoderSHA1(slice<byte> pass, any hash) {
    var h = sha1.Sum(pass);
    return h[..];
}

public static Func<slice<byte>, any, slice<byte>> CryptEncoderSSHA1(@string salt) {
    return [GoFunc("CryptEncoderSSHA1.func1")] (slice<byte> pass, any hash) => {
        var s = slice<byte>(salt);
        var p = appendꓸꓸꓸ(pass, s);
        var h = sha1.Sum(p);
        return h[..];
    };
}

public static slice<byte> CryptEncoderSHA256(slice<byte> pass, any hash) {
    var h = sha256.Sum256(pass);
    return h[..];
}

public static Func<slice<byte>, any, slice<byte>> CryptEncoderSSHA256(@string salt) {
    return [GoFunc("CryptEncoderSSHA256.func1")] (slice<byte> pass, any hash) => {
        var s = slice<byte>(salt);
        var p = appendꓸꓸꓸ(pass, s);
        var h = sha256.Sum256(p);
        return h[..];
    };
}

public static slice<byte> CryptEncoderSHA384(slice<byte> pass, any hash) {
    var h = sha512.Sum384(pass);
    return h[..];
}

public static Func<slice<byte>, any, slice<byte>> CryptEncoderSSHA384(@string salt) {
    return [GoFunc("CryptEncoderSSHA384.func1")] (slice<byte> pass, any hash) => {
        var s = slice<byte>(salt);
        var p = appendꓸꓸꓸ(pass, s);
        var h = sha512.Sum384(p);
        return h[..];
    };
}

public static slice<byte> CryptEncoderSHA512(slice<byte> pass, any hash) {
    var h = sha512.Sum512(pass);
    return h[..];
}

public static Func<slice<byte>, any, slice<byte>> CryptEncoderSSHA512(@string salt) {
    return [GoFunc("CryptEncoderSSHA512.func1")] (slice<byte> pass, any hash) => {
        var s = slice<byte>(salt);
        var p = appendꓸꓸꓸ(pass, s);
        var h = sha512.Sum512(p);
        return h[..];
    };
}

} // end sqlite3_package
