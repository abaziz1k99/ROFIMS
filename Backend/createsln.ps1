param(
    [Parameter()]
    [String]$solution="rofims"
)

$solutionfile=$solution+".sln"
dotnet new sln -n $solution
dotnet sln $solutionfile add (Get-ChildItem -re *.csproj)
