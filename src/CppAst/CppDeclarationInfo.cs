// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

namespace CppAst;

/// <summary>Optional Clang metadata for a declaration, evaluated for the parser's target.</summary>
/// <param name="Usr">Clang's unified symbol resolution identifier, or an empty string when unavailable.</param>
/// <param name="IsUnavailable">True for inaccessible or unavailable declarations, not deprecated ones.</param>
/// <param name="IsObjCOptional">True for optional Objective-C protocol members.</param>
public readonly record struct CppDeclarationInfo(string Usr, bool IsUnavailable, bool IsObjCOptional);
