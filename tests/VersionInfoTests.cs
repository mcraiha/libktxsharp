using System;
using System.Reflection;
using NUnit.Framework;
using KtxSharp;

namespace Tests;

public class VersionInfoTests
{
	[Test]
	public void GetVersionTest()
	{
		// Arrange
		Assembly ktxAssembly = typeof(VersionInfo).Assembly;
		string expectedInformationalVersion = ktxAssembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
		Version assemblyVersion = ktxAssembly.GetName().Version;
		string expectedPrefix = $"{assemblyVersion.Major}.{assemblyVersion.Minor}.{assemblyVersion.Build}";

		// Act
		string version = VersionInfo.GetVersion();

		// Assert
		Assert.That(version, Is.Not.Null.And.Not.Empty);
		Assert.That(version, Is.EqualTo(expectedInformationalVersion));
		Assert.That(version, Does.StartWith(expectedPrefix));
	}
}