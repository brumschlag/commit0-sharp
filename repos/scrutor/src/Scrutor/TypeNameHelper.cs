// Copyright(c) .NET Foundation and Contributors
//
// All rights reserved.
//
// Licensed under the Apache License, Version 2.0 (the "License"); you may not use
// this file except in compliance with the License. You may obtain a copy of the
// License at
//
// http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software distributed
// under the License is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR
// CONDITIONS OF ANY KIND, either express or implied. See the License for the
// specific language governing permissions and limitations under the License.
//
// From https://github.com/dotnet/aspnetcore/blob/b1dcacabec1aeacef72c9aa2909f1cb49993fa73/src/Shared/TypeNameHelper/TypeNameHelper.cs
// ReSharper disable All
using System;
using System.Text;
using System.Collections.Generic;

namespace Microsoft.Extensions.Internal
{
    internal static class TypeNameHelper
    {
        private const char DefaultNestedTypeDelimiter = '+';
        private static readonly Dictionary<Type, string> _builtInTypeNames = new Dictionary<Type, string>
        {
            {
                typeof(void),
                "void"
            },
            {
                typeof(bool),
                "bool"
            },
            {
                typeof(byte),
                "byte"
            },
            {
                typeof(char),
                "char"
            },
            {
                typeof(decimal),
                "decimal"
            },
            {
                typeof(double),
                "double"
            },
            {
                typeof(float),
                "float"
            },
            {
                typeof(int),
                "int"
            },
            {
                typeof(long),
                "long"
            },
            {
                typeof(object),
                "object"
            },
            {
                typeof(sbyte),
                "sbyte"
            },
            {
                typeof(short),
                "short"
            },
            {
                typeof(string),
                "string"
            },
            {
                typeof(uint),
                "uint"
            },
            {
                typeof(ulong),
                "ulong"
            },
            {
                typeof(ushort),
                "ushort"
            }
        };
        public static string? GetTypeDisplayName(object item, bool fullName = true)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// Pretty print a type name.
        /// </summary>
        /// <param name = "type">The <see cref = "Type"/>.</param>
        /// <param name = "fullName"><c>true</c> to print a fully qualified name.</param>
        /// <param name = "includeGenericParameterNames"><c>true</c> to include generic parameter names.</param>
        /// <param name = "includeGenericParameters"><c>true</c> to include generic parameters.</param>
        /// <param name = "nestedTypeDelimiter">Character to use as a delimiter in nested type names</param>
        /// <returns>The pretty printed type name.</returns>
        public static string GetTypeDisplayName(Type type, bool fullName = true, bool includeGenericParameterNames = false, bool includeGenericParameters = true, char nestedTypeDelimiter = DefaultNestedTypeDelimiter)
        {
            throw new System.NotImplementedException();
        }

        private static void ProcessType(StringBuilder builder, Type type, in DisplayNameOptions options)
        {
            throw new System.NotImplementedException();
        }

        private static void ProcessArrayType(StringBuilder builder, Type type, in DisplayNameOptions options)
        {
            throw new System.NotImplementedException();
        }

        private static void ProcessGenericType(StringBuilder builder, Type type, Type[] genericArguments, int length, in DisplayNameOptions options)
        {
            throw new System.NotImplementedException();
        }

        private readonly struct DisplayNameOptions
        {
            public DisplayNameOptions(bool fullName, bool includeGenericParameterNames, bool includeGenericParameters, char nestedTypeDelimiter)
            {
                throw new System.NotImplementedException();
            }

            public bool FullName { get; }
            public bool IncludeGenericParameters { get; }
            public bool IncludeGenericParameterNames { get; }
            public char NestedTypeDelimiter { get; }
        }
    }
}