using Xunit.Sdk;
using Xunit.v3;

// The game's singletons (the sound, the input source) and its random numbers are shared, so the specs must run one
// at a time
[assembly: Parallelization(Mode = ParallelMode.None)]
