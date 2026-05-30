using System.Text.Json;
using FNF.EscrowAutomation.CPL.Application.DTOs;
using FNF.EscrowAutomation.CPL.Application.Interfaces;

namespace FNF.EscrowAutomation.CPL.Application.Services
{
    public class ValidationService : IValidationService
    {
        private readonly IMockSpsService _mockSpsService;

        public ValidationService(IMockSpsService mockSpsService)
        {
            _mockSpsService = mockSpsService;
        }

        public async Task<ValidationResultDto> ValidateOrderAsync(
            string orderId,
            string extractedJson)
        {
            var validationResult = new ValidationResultDto();

            var extractedData =
                JsonSerializer.Deserialize<ExtractedContentDto>(
                    extractedJson,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            if (extractedData == null)
            {
                validationResult.IsValid = false;
                validationResult.Errors.Add(
                    "Unable to deserialize extracted JSON.");

                return validationResult;
            }

            var spsData =
                await _mockSpsService.GetOrderDetailsAsync(orderId);

            if (extractedData.EscrowReferenceNumber !=
                spsData.EscrowReferenceNumber)
            {
                validationResult.Errors.Add(
                    "EscrowReferenceNumber mismatch.");
            }

            if (extractedData.BeneficiaryName !=
                spsData.BeneficiaryName)
            {
                validationResult.Errors.Add(
                    "BeneficiaryName mismatch.");
            }

            if (extractedData.EscrowAmount !=
                spsData.EscrowAmount)
            {
                validationResult.Errors.Add(
                    "EscrowAmount mismatch.");
            }

            validationResult.IsValid =
                validationResult.Errors.Count == 0;

            return validationResult;
        }
    }
}