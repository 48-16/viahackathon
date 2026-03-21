namespace InterestMatch.Api.DTOs.Matches;

// Backward-compatible type name. The payload now matches the Python matching engine /match contract.
public sealed class MlMatchPayloadResponse : MatchEngineRequestPayload
{
}

public sealed class MlCandidateResponse : MatchEngineUserPayload
{
}
