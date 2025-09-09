using System.Runtime.CompilerServices;

// This class is used so the main project internals access modifier can be accessed with in a test
[assembly: InternalsVisibleTo("Weather.Api.Tests.Integration")]
[assembly: InternalsVisibleTo("Weather.Api.Tests.Unit")]
