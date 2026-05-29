Extract structured data from the escrow agreement document.

Return ONLY valid JSON.

Expected JSON format:
```json
{
  "escrowReferenceNumber": "",
  "agreementDate": "",
  "escrowAgentName": "",
  "depositorName": "",
  "beneficiaryName": "",
  "escrowAmount": "",
  "escrowExpiryDate": "",
  "amlVerificationStatus": "",
}
```

Rules:
- Do not return explanations
- Do not return markdown
- Return only valid JSON
- If value not found return empty string