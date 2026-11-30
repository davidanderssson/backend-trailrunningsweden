using TRS_Lib.Models;

namespace TRS_Lib.Data.Seed;

// The world's countries with Swedish names: the 193 UN member states, the observer states
// Vatikanstaten and Palestina, plus Kosovo and Taiwan. Sverige is seeded separately with id 1
// (see SwedenSeed); these get id 2 and up from their position.
// Only ever append, never reorder or remove entries, since the ids come from the positions.
public static class WorldCountriesSeed
{
    private const int FirstId = SwedenSeed.SwedenId + 1;

    private static readonly string[] Countries =
    [
        "Afghanistan", "Albanien", "Algeriet", "Andorra", "Angola", "Antigua och Barbuda", "Argentina", "Armenien",
        "Australien", "Azerbajdzjan", "Bahamas", "Bahrain", "Bangladesh", "Barbados", "Belarus", "Belgien",
        "Belize", "Benin", "Bhutan", "Bolivia", "Bosnien och Hercegovina", "Botswana", "Brasilien", "Brunei",
        "Bulgarien", "Burkina Faso", "Burundi", "Centralafrikanska republiken", "Chile", "Colombia", "Costa Rica", "Cypern",
        "Danmark", "Djibouti", "Dominica", "Dominikanska republiken", "Ecuador", "Egypten", "Ekvatorialguinea", "Elfenbenskusten",
        "El Salvador", "Eritrea", "Estland", "Eswatini", "Etiopien", "Fiji", "Filippinerna", "Finland",
        "Frankrike", "Förenade arabemiraten", "Gabon", "Gambia", "Georgien", "Ghana", "Grekland", "Grenada",
        "Guatemala", "Guinea", "Guinea-Bissau", "Guyana", "Haiti", "Honduras", "Indien", "Indonesien",
        "Irak", "Iran", "Irland", "Island", "Israel", "Italien", "Jamaica", "Japan",
        "Jemen", "Jordanien", "Kambodja", "Kamerun", "Kanada", "Kap Verde", "Kazakstan", "Kenya",
        "Kina", "Kirgizistan", "Kiribati", "Komorerna", "Kongo-Brazzaville", "Kongo-Kinshasa", "Kosovo", "Kroatien",
        "Kuba", "Kuwait", "Laos", "Lesotho", "Lettland", "Libanon", "Liberia", "Libyen",
        "Liechtenstein", "Litauen", "Luxemburg", "Madagaskar", "Malawi", "Malaysia", "Maldiverna", "Mali",
        "Malta", "Marocko", "Marshallöarna", "Mauretanien", "Mauritius", "Mexiko", "Mikronesiska federationen", "Moçambique",
        "Moldavien", "Monaco", "Mongoliet", "Montenegro", "Myanmar", "Namibia", "Nauru", "Nederländerna",
        "Nepal", "Nicaragua", "Niger", "Nigeria", "Nordkorea", "Nordmakedonien", "Norge", "Nya Zeeland",
        "Oman", "Pakistan", "Palau", "Palestina", "Panama", "Papua Nya Guinea", "Paraguay", "Peru",
        "Polen", "Portugal", "Qatar", "Rumänien", "Rwanda", "Ryssland", "Saint Kitts och Nevis", "Saint Lucia",
        "Saint Vincent och Grenadinerna", "Salomonöarna", "Samoa", "San Marino", "São Tomé och Príncipe", "Saudiarabien", "Schweiz", "Senegal",
        "Serbien", "Seychellerna", "Sierra Leone", "Singapore", "Slovakien", "Slovenien", "Somalia", "Spanien",
        "Sri Lanka", "Storbritannien", "Sudan", "Surinam", "Sydafrika", "Sydkorea", "Sydsudan", "Syrien",
        "Tadzjikistan", "Taiwan", "Tanzania", "Tchad", "Thailand", "Tjeckien", "Togo", "Tonga",
        "Trinidad och Tobago", "Tunisien", "Turkiet", "Turkmenistan", "Tuvalu", "Tyskland", "Uganda", "Ukraina",
        "Ungern", "Uruguay", "USA", "Uzbekistan", "Vanuatu", "Vatikanstaten", "Venezuela", "Vietnam",
        "Zambia", "Zimbabwe", "Österrike", "Östtimor"
    ];

    // Shown in the default country list, together with Sverige
    private static readonly HashSet<string> Nordic = ["Danmark", "Finland", "Island", "Norge"];

    public static IEnumerable<Country> GetCountries() =>
        Countries.Select((name, index) => new Country { Id = FirstId + index, Name = name, Display = Nordic.Contains(name) });
}
