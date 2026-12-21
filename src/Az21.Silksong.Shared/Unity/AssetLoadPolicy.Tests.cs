namespace Az21.Silksong.Shared.Unity.Tests;

public sealed class AssetLoadPolicyTests
{
    [Test]
    [Arguments(AssetLoadState.Unloaded, true, false, AssetLoadAction.None)]
    [Arguments(AssetLoadState.Loaded, true, false, AssetLoadAction.None)]
    [Arguments(AssetLoadState.Unloaded, false, false, AssetLoadAction.StartAddressablesLoad)]
    [Arguments(AssetLoadState.Loading, false, true, AssetLoadAction.None)]
    [Arguments(AssetLoadState.Loading, false, false, AssetLoadAction.StartAddressablesLoad)]
    [Arguments(AssetLoadState.Loaded, false, false, AssetLoadAction.StartAddressablesLoad)]
    [Arguments(AssetLoadState.Loaded, false, true, AssetLoadAction.None)]
    [Arguments(AssetLoadState.Failed, false, false, AssetLoadAction.None)]
    [Arguments(AssetLoadState.Failed, false, true, AssetLoadAction.None)]
    public async Task EvaluateEnsure_WithSlotState_ReturnsExpectedAction(
        AssetLoadState state,
        bool hasLiveAsset,
        bool hasValidHandle,
        AssetLoadAction expected
    )
    {
        AssetLoadAction actual = AssetLoadPolicy.EvaluateEnsure(state, hasLiveAsset, hasValidHandle);
        await Assert.That(actual).IsEqualTo(expected);
    }

    [Test]
    public async Task EvaluateEnsure_WithUndefinedState_ThrowsArgumentOutOfRangeException() =>
        await Assert.That(() => AssetLoadPolicy.EvaluateEnsure((AssetLoadState)99, false, false))
            .Throws<ArgumentOutOfRangeException>();

    [Test]
    public async Task EvaluateCompletion_WhenDisposed_IgnoresResultAndDefersReleaseToDispose()
    {
        AssetLoadCompletionDecision actual = AssetLoadPolicy.EvaluateCompletion(true, true, true);

        await Assert.That(actual).IsEqualTo(new(false, false, AssetLoadState.Unloaded));
    }

    [Test]
    public async Task EvaluateCompletion_WhenSucceededWithResult_StoresAndPinsAsset()
    {
        AssetLoadCompletionDecision actual = AssetLoadPolicy.EvaluateCompletion(false, true, true);

        await Assert.That(actual).IsEqualTo(new(true, false, AssetLoadState.Loaded));
    }

    [Test]
    [Arguments(false, false)]
    [Arguments(false, true)]
    [Arguments(true, false)]
    public async Task EvaluateCompletion_WhenFailedOrNullResult_ReleasesHandleAndMarksFailed(
        bool succeeded,
        bool hasResult
    )
    {
        AssetLoadCompletionDecision actual = AssetLoadPolicy.EvaluateCompletion(false, succeeded, hasResult);

        await Assert.That(actual).IsEqualTo(new(false, true, AssetLoadState.Failed));
    }
}
