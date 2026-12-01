## 2.0.0 - 2026-12-01
### Breaking Changes
* **`IProductsClient.CreateOrUpdateAsync`** now returns `WithRawResponseTask<CreateOrUpdateProductsResponse>` instead of `WithRawResponseTask<OneOf<CreateProductsResponse, UpdateProductsResponse>>`. Update callers to use the new concrete type instead of pattern-matching on the `OneOf` union.
* **`ICancelSurveyClient.RetrieveAsync`** now returns `WithRawResponseTask<CancelSurveyResponse>` instead of `WithRawResponseTask<OneOf<CancelSurveyReasonsResponse, CancelSurveyRecordedResponse>>`. Update callers to use the new concrete type instead of pattern-matching on the `OneOf` union.
### Added
* **`Error` enum value** added to `AddCodesSuccessResponseResult`, `DeleteCodesSuccessResponseResult`, and `DeleteCouponSuccessResponseResult` to represent error outcomes alongside the existing `Success` value.
* **`CancelSurveyResponse`** now includes `reasons` and `cancelSurvey` fields, providing richer cancellation survey data in a single response type.

