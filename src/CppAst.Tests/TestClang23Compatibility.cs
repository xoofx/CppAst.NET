// Copyright (c) Alexandre Mutel. All rights reserved.
// Licensed under the BSD-Clause 2 license.
// See license.txt file in the project root for full license information.

using System.Linq;

namespace CppAst.Tests;

public class TestClang23Compatibility : InlineTestBase
{
    [Test]
    public void TestBuiltinSizeReturnType()
    {
        ParseAssert("""
            typedef __SIZE_TYPE__ size_t;
            size_t strlen(const char *text);
            """,
            compilation =>
            {
                Assert.False(compilation.HasErrors);
                Assert.AreEqual(0, compilation.Diagnostics.Messages.Count);
                var function = compilation.Functions.Single(x => x.Name == "strlen");
                Assert.AreEqual(CppPrimitiveType.UnsignedLong, function.ReturnType.GetCanonicalType());
            },
            new CppParserOptions
            {
                ParserKind = CppParserKind.C,
                TargetCpu = CppTargetCpu.ARM64,
                TargetVendor = "apple",
                TargetSystem = "darwin",
            });
    }
}
