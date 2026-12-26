// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace System.Diagnostics;

#if !NET7_0_OR_GREATER
public sealed class UnreachableException : Exception
{
	private const string s_defaultMessage = "The program executed an instruction that was thought to be unreachable.";

	public UnreachableException()
		: base(s_defaultMessage)
	{
	}

	public UnreachableException(string? message)
		: base(message ?? s_defaultMessage)
	{
	}

	public UnreachableException(string? message, Exception? innerException)
		: base(message ?? s_defaultMessage, innerException)
	{
	}
}
#endif
