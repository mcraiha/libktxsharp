using System.Reflection;

namespace KtxSharp;

/// <summary>
/// Version info static class
/// </summary>
public static class VersionInfo
{
	/// <summary>
	/// Get version
	/// </summary>
	/// <returns>Version string</returns>
	public static string GetVersion()
	{
		Assembly assembly = typeof(VersionInfo).Assembly;
		string? informationalVersion = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
		if (!string.IsNullOrEmpty(informationalVersion))
		{
			return informationalVersion;
		}

		return assembly.GetName().Version?.ToString() ?? string.Empty;
	}
}