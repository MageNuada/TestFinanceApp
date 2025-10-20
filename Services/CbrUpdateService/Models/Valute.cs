using System.Xml.Serialization;

namespace CbrUpdateService.Models;

[XmlRoot(ElementName = "ValCurs")]
public class ValCurs
{
    [XmlAttribute(AttributeName = "Date")]
    public string Date { get; set; } = string.Empty;

    [XmlAttribute(AttributeName = "name")]
    public string Name { get; set; } = string.Empty;

    [XmlElement(ElementName = "Valute")]
    public List<Valute> Valutes { get; set; } = [];
}

public class Valute
{
    [XmlElement(ElementName = "NumCode")]
    public string NumCode { get; set; } = string.Empty;

    [XmlElement(ElementName = "CharCode")]
    public string CharCode { get; set; } = string.Empty;

    [XmlElement(ElementName = "Nominal")]
    public int Nominal { get; set; }

    [XmlElement(ElementName = "Name")]
    public string Name { get; set; } = string.Empty;

    [XmlElement(ElementName = "Value")]
    public string ValueString { get; set; } = string.Empty;

    [XmlIgnore]
    public double Value => double.Parse(ValueString);

    [XmlElement(ElementName = "VunitRate")]
    public string VunitRateString { get; set; } = string.Empty;

    [XmlIgnore]
    public double VunitRate => double.Parse(VunitRateString);
}