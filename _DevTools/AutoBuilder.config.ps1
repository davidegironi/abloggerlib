
#solution name to build
$solutionName = "ABLoggerLib"

#set version
$versionMajor = "1"
$versionMinor = "1"
$versionBuild = GetVersionBuild
$versionRevision = "3"
#build version number
$assemblyVersion = GetVersion $versionMajor $versionMinor $versionBuild $versionRevision
$fileVersion = $assemblyVersion

#base folder for of the solution
$baseDir  = Resolve-Path .\..\

#release folder for of the solution
$releaseDir = Resolve-Path .\..\..\Release

#builder parameters
$buildDebugAndRelease = $false
$treatWarningsAsErrors = $true
$releaseDebugFiles = $false

#remove elder release builds for the actual version
$removeElderReleaseWithSameVersion = $true

#folders and files to exclude from the packaged release Source
$releaseSrcExcludeFolders = @('"_DevTools"', '".git"');
$releaseSrcExcludeFiles = @('".git*"');

#builds array
#include here all the solutions file to build	
$builds = @(
	@{
		#solutions filename (.sln)
		Name = "ABLoggerLib";
		#msbuild optionals contants
		Constants = "";
		#projects to exclude from the release binary package
		ReleaseBinExcludeProjects = @(
			@{
				Name = "ABLoggerEvents.SpeedTest";
			},
			@{
				Name = "ABLoggerEvents.Test";
			},
			@{
				Name = "ABLoggerEvents.TestConsole";
			},
			@{
				Name = "ABLoggerSQL.SpeedTest";
			},
			@{
				Name = "ABLoggerSQL.Test";
			},
			@{
				Name = "ABLoggerSQL.TestConsole";
			}
			@{
				Name = "ABLoggerSQLEntityUI.Debug";
			},
			@{
				Name = "ABLoggerSQLEntity.Test";
			},
			@{
				Name = "ABLoggerSQLEntity.TestConsole";
			}
		);
		#files to include in the release binary package
		ReleaseBinIncludeFiles = @();
		#unit tests to run
		Tests = @(
			@{
				Name = "ABLoggerEvents.Test";
				TestDll = "ABLoggerEvents.Test.dll"
			},
			@{
				Name = "ABLoggerSQL.Test";
				TestDll = "ABLoggerSQL.Test.dll"
			},
			@{
				Name = "ABLoggerSQLEntity.Test";
				TestDll = "ABLoggerSQLEntity.Test.dll"
			}
		);
		#commands to run before packaging of the release source
		ReleaseSrcCmd = @(
			@{
				Cmd = ".\dbsql-backuptsql.bat Src"
			},
			@{
				Cmd = ".\dbsql-backupsqlschema.bat Src"
			}
		);
		#commands to run before packaging of the release source
		ReleaseBinCmd = @(
			@{
				Cmd = ".\copylicense.bat"
			}
		);
	};
)