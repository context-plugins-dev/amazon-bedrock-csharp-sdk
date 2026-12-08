using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Configure guardrail type when the PII entity is detected. The following PIIs are used to block or mask sensitive information: General ADDRESS A physical address, such as "100 Main Street, Anytown, USA" or "Suite #12, Building 123". An address can include information such as the street, building, location, city, state, country, county, zip code, precinct, and neighborhood. AGE An individual's age, including the quantity and unit of time. For example, in the phrase "I am 40 years old," Guardrails recognizes "40 years" as an age. NAME An individual's name. This entity type does not include titles
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeGuardrailPiiEntityConfig>))]
public sealed class TypeGuardrailPiiEntityConfig : OpenStringEnum<TypeGuardrailPiiEntityConfig>
{
    private TypeGuardrailPiiEntityConfig(string value) : base(value)
    {
    }

    public static readonly TypeGuardrailPiiEntityConfig Address = new("ADDRESS");

    public static readonly TypeGuardrailPiiEntityConfig Age = new("AGE");

    public static readonly TypeGuardrailPiiEntityConfig AwsAccessKey = new("AWS_ACCESS_KEY");

    public static readonly TypeGuardrailPiiEntityConfig AwsSecretKey = new("AWS_SECRET_KEY");

    public static readonly TypeGuardrailPiiEntityConfig CaHealthNumber = new("CA_HEALTH_NUMBER");

    public static readonly TypeGuardrailPiiEntityConfig CaSocialInsuranceNumber = new("CA_SOCIAL_INSURANCE_NUMBER");

    public static readonly TypeGuardrailPiiEntityConfig CreditDebitCardCvv = new("CREDIT_DEBIT_CARD_CVV");

    public static readonly TypeGuardrailPiiEntityConfig CreditDebitCardExpiry = new("CREDIT_DEBIT_CARD_EXPIRY");

    public static readonly TypeGuardrailPiiEntityConfig CreditDebitCardNumber = new("CREDIT_DEBIT_CARD_NUMBER");

    public static readonly TypeGuardrailPiiEntityConfig DriverId = new("DRIVER_ID");

    public static readonly TypeGuardrailPiiEntityConfig Email = new("EMAIL");

    public static readonly TypeGuardrailPiiEntityConfig InternationalBankAccountNumber = new(
        "INTERNATIONAL_BANK_ACCOUNT_NUMBER");

    public static readonly TypeGuardrailPiiEntityConfig IpAddress = new("IP_ADDRESS");

    public static readonly TypeGuardrailPiiEntityConfig LicensePlate = new("LICENSE_PLATE");

    public static readonly TypeGuardrailPiiEntityConfig MacAddress = new("MAC_ADDRESS");

    public static readonly TypeGuardrailPiiEntityConfig Name = new("NAME");

    public static readonly TypeGuardrailPiiEntityConfig Password = new("PASSWORD");

    public static readonly TypeGuardrailPiiEntityConfig Phone = new("PHONE");

    public static readonly TypeGuardrailPiiEntityConfig Pin = new("PIN");

    public static readonly TypeGuardrailPiiEntityConfig SwiftCode = new("SWIFT_CODE");

    public static readonly TypeGuardrailPiiEntityConfig UkNationalHealthServiceNumber = new(
        "UK_NATIONAL_HEALTH_SERVICE_NUMBER");

    public static readonly TypeGuardrailPiiEntityConfig UkNationalInsuranceNumber = new("UK_NATIONAL_INSURANCE_NUMBER");

    public static readonly TypeGuardrailPiiEntityConfig UkUniqueTaxpayerReferenceNumber = new(
        "UK_UNIQUE_TAXPAYER_REFERENCE_NUMBER");

    public static readonly TypeGuardrailPiiEntityConfig Url = new("URL");

    public static readonly TypeGuardrailPiiEntityConfig Username = new("USERNAME");

    public static readonly TypeGuardrailPiiEntityConfig UsBankAccountNumber = new("US_BANK_ACCOUNT_NUMBER");

    public static readonly TypeGuardrailPiiEntityConfig UsBankRoutingNumber = new("US_BANK_ROUTING_NUMBER");

    public static readonly TypeGuardrailPiiEntityConfig UsIndividualTaxIdentificationNumber = new(
        "US_INDIVIDUAL_TAX_IDENTIFICATION_NUMBER");

    public static readonly TypeGuardrailPiiEntityConfig UsPassportNumber = new("US_PASSPORT_NUMBER");

    public static readonly TypeGuardrailPiiEntityConfig UsSocialSecurityNumber = new("US_SOCIAL_SECURITY_NUMBER");

    public static readonly TypeGuardrailPiiEntityConfig VehicleIdentificationNumber = new(
        "VEHICLE_IDENTIFICATION_NUMBER");

    public TResult Match<TResult>(Func<TResult> onAddress,
        Func<TResult> onAge,
        Func<TResult> onAwsAccessKey,
        Func<TResult> onAwsSecretKey,
        Func<TResult> onCaHealthNumber,
        Func<TResult> onCaSocialInsuranceNumber,
        Func<TResult> onCreditDebitCardCvv,
        Func<TResult> onCreditDebitCardExpiry,
        Func<TResult> onCreditDebitCardNumber,
        Func<TResult> onDriverId,
        Func<TResult> onEmail,
        Func<TResult> onInternationalBankAccountNumber,
        Func<TResult> onIpAddress,
        Func<TResult> onLicensePlate,
        Func<TResult> onMacAddress,
        Func<TResult> onName,
        Func<TResult> onPassword,
        Func<TResult> onPhone,
        Func<TResult> onPin,
        Func<TResult> onSwiftCode,
        Func<TResult> onUkNationalHealthServiceNumber,
        Func<TResult> onUkNationalInsuranceNumber,
        Func<TResult> onUkUniqueTaxpayerReferenceNumber,
        Func<TResult> onUrl,
        Func<TResult> onUsername,
        Func<TResult> onUsBankAccountNumber,
        Func<TResult> onUsBankRoutingNumber,
        Func<TResult> onUsIndividualTaxIdentificationNumber,
        Func<TResult> onUsPassportNumber,
        Func<TResult> onUsSocialSecurityNumber,
        Func<TResult> onVehicleIdentificationNumber,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Address => onAddress(),
            _ when this == Age => onAge(),
            _ when this == AwsAccessKey => onAwsAccessKey(),
            _ when this == AwsSecretKey => onAwsSecretKey(),
            _ when this == CaHealthNumber => onCaHealthNumber(),
            _ when this == CaSocialInsuranceNumber => onCaSocialInsuranceNumber(),
            _ when this == CreditDebitCardCvv => onCreditDebitCardCvv(),
            _ when this == CreditDebitCardExpiry => onCreditDebitCardExpiry(),
            _ when this == CreditDebitCardNumber => onCreditDebitCardNumber(),
            _ when this == DriverId => onDriverId(),
            _ when this == Email => onEmail(),
            _ when this == InternationalBankAccountNumber => onInternationalBankAccountNumber(),
            _ when this == IpAddress => onIpAddress(),
            _ when this == LicensePlate => onLicensePlate(),
            _ when this == MacAddress => onMacAddress(),
            _ when this == Name => onName(),
            _ when this == Password => onPassword(),
            _ when this == Phone => onPhone(),
            _ when this == Pin => onPin(),
            _ when this == SwiftCode => onSwiftCode(),
            _ when this == UkNationalHealthServiceNumber => onUkNationalHealthServiceNumber(),
            _ when this == UkNationalInsuranceNumber => onUkNationalInsuranceNumber(),
            _ when this == UkUniqueTaxpayerReferenceNumber => onUkUniqueTaxpayerReferenceNumber(),
            _ when this == Url => onUrl(),
            _ when this == Username => onUsername(),
            _ when this == UsBankAccountNumber => onUsBankAccountNumber(),
            _ when this == UsBankRoutingNumber => onUsBankRoutingNumber(),
            _ when this == UsIndividualTaxIdentificationNumber => onUsIndividualTaxIdentificationNumber(),
            _ when this == UsPassportNumber => onUsPassportNumber(),
            _ when this == UsSocialSecurityNumber => onUsSocialSecurityNumber(),
            _ when this == VehicleIdentificationNumber => onVehicleIdentificationNumber(),
            _ => otherwise(Value)
        };

    public void Match(Action onAddress,
        Action onAge,
        Action onAwsAccessKey,
        Action onAwsSecretKey,
        Action onCaHealthNumber,
        Action onCaSocialInsuranceNumber,
        Action onCreditDebitCardCvv,
        Action onCreditDebitCardExpiry,
        Action onCreditDebitCardNumber,
        Action onDriverId,
        Action onEmail,
        Action onInternationalBankAccountNumber,
        Action onIpAddress,
        Action onLicensePlate,
        Action onMacAddress,
        Action onName,
        Action onPassword,
        Action onPhone,
        Action onPin,
        Action onSwiftCode,
        Action onUkNationalHealthServiceNumber,
        Action onUkNationalInsuranceNumber,
        Action onUkUniqueTaxpayerReferenceNumber,
        Action onUrl,
        Action onUsername,
        Action onUsBankAccountNumber,
        Action onUsBankRoutingNumber,
        Action onUsIndividualTaxIdentificationNumber,
        Action onUsPassportNumber,
        Action onUsSocialSecurityNumber,
        Action onVehicleIdentificationNumber,
        Action<string> otherwise)
    {
        if (this == Address) onAddress();
        else if (this == Age) onAge();
        else if (this == AwsAccessKey) onAwsAccessKey();
        else if (this == AwsSecretKey) onAwsSecretKey();
        else if (this == CaHealthNumber) onCaHealthNumber();
        else if (this == CaSocialInsuranceNumber) onCaSocialInsuranceNumber();
        else if (this == CreditDebitCardCvv) onCreditDebitCardCvv();
        else if (this == CreditDebitCardExpiry) onCreditDebitCardExpiry();
        else if (this == CreditDebitCardNumber) onCreditDebitCardNumber();
        else if (this == DriverId) onDriverId();
        else if (this == Email) onEmail();
        else if (this == InternationalBankAccountNumber) onInternationalBankAccountNumber();
        else if (this == IpAddress) onIpAddress();
        else if (this == LicensePlate) onLicensePlate();
        else if (this == MacAddress) onMacAddress();
        else if (this == Name) onName();
        else if (this == Password) onPassword();
        else if (this == Phone) onPhone();
        else if (this == Pin) onPin();
        else if (this == SwiftCode) onSwiftCode();
        else if (this == UkNationalHealthServiceNumber) onUkNationalHealthServiceNumber();
        else if (this == UkNationalInsuranceNumber) onUkNationalInsuranceNumber();
        else if (this == UkUniqueTaxpayerReferenceNumber) onUkUniqueTaxpayerReferenceNumber();
        else if (this == Url) onUrl();
        else if (this == Username) onUsername();
        else if (this == UsBankAccountNumber) onUsBankAccountNumber();
        else if (this == UsBankRoutingNumber) onUsBankRoutingNumber();
        else if (this == UsIndividualTaxIdentificationNumber) onUsIndividualTaxIdentificationNumber();
        else if (this == UsPassportNumber) onUsPassportNumber();
        else if (this == UsSocialSecurityNumber) onUsSocialSecurityNumber();
        else if (this == VehicleIdentificationNumber) onVehicleIdentificationNumber();
        else otherwise(Value);
    }
}
