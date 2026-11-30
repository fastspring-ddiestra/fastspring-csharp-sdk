namespace DFS;

public partial interface IEventsClient
{
    /// <summary>
    /// Returns a list of processed events within a specific time range.
    /// </summary>
    WithRawResponseTask<GetEventsResponse> ListProcessedAsync(
        ListProcessedEventsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a list of unprocessed events within a specific time range.
    ///
    /// After you retrieve a missed event, you can mark it as processed by posting to the `/events` endpoint.
    /// </summary>
    WithRawResponseTask<GetEventsResponseUnprocessed> ListUnprocessedAsync(
        ListUnprocessedEventsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Marks an event with the given `event_id` as either **processed** or **unprocessed**.
    /// </summary>
    WithRawResponseTask<EventsUpdateResponse> UpdateAsync(
        UpdateasingleeventRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
