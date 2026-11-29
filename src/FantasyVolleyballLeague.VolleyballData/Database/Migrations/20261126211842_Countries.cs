using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FantasyVolleyballLeague.VolleyballData.Database.Migrations
{
    /// <inheritdoc />
    public partial class Countries : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_League_LeagueCountry_CountryId",
                table: "League");

            migrationBuilder.DropTable(
                name: "LeagueCountry");

            migrationBuilder.AddColumn<int>(
                name: "NationalityId",
                table: "Player",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Country",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Code = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Country", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Country",
                columns: new[] { "Id", "Code", "Name" },
                values: new object[,]
                {
                    { 4, "af", "Afghanistan" },
                    { 8, "al", "Albania" },
                    { 10, "aq", "Antarctica" },
                    { 12, "dz", "Algeria" },
                    { 16, "as", "American Samoa" },
                    { 20, "ad", "Andorra" },
                    { 24, "ao", "Angola" },
                    { 28, "ag", "Antigua & Barbuda" },
                    { 31, "az", "Azerbaijan" },
                    { 32, "ar", "Argentina" },
                    { 36, "au", "Australia" },
                    { 40, "at", "Austria" },
                    { 44, "bs", "Bahamas" },
                    { 48, "bh", "Bahrain" },
                    { 50, "bd", "Bangladesh" },
                    { 51, "am", "Armenia" },
                    { 52, "bb", "Barbados" },
                    { 56, "be", "Belgium" },
                    { 60, "bm", "Bermuda" },
                    { 64, "bt", "Bhutan" },
                    { 68, "bo", "Bolivia" },
                    { 70, "ba", "Bosnia & Herzegovina" },
                    { 72, "bw", "Botswana" },
                    { 74, "bv", "Bouvet Island" },
                    { 76, "br", "Brazil" },
                    { 84, "bz", "Belize" },
                    { 86, "io", "British Indian Ocean Territory" },
                    { 90, "sb", "Solomon Islands" },
                    { 92, "vg", "British Virgin Islands" },
                    { 96, "bn", "Brunei" },
                    { 100, "bg", "Bulgaria" },
                    { 104, "mm", "Myanmar" },
                    { 108, "bi", "Burundi" },
                    { 112, "by", "Belarus" },
                    { 116, "kh", "Cambodia" },
                    { 120, "cm", "Cameroon" },
                    { 124, "ca", "Canada" },
                    { 132, "cv", "Cabo Verde" },
                    { 136, "ky", "Cayman Islands" },
                    { 140, "cf", "Central African Republic" },
                    { 144, "lk", "Sri Lanka" },
                    { 148, "td", "Chad" },
                    { 152, "cl", "Chile" },
                    { 156, "cn", "China" },
                    { 158, "tw", "Taiwan" },
                    { 162, "cx", "Christmas Island" },
                    { 166, "cc", "Cocos (Keeling) Islands" },
                    { 170, "co", "Colombia" },
                    { 174, "km", "Comoros" },
                    { 175, "yt", "Mayotte" },
                    { 178, "cg", "Congo" },
                    { 180, "cd", "Congo (DRC)" },
                    { 184, "ck", "Cook Islands" },
                    { 188, "cr", "Costa Rica" },
                    { 191, "hr", "Croatia" },
                    { 192, "cu", "Cuba" },
                    { 196, "cy", "Cyprus" },
                    { 203, "cz", "Czechia" },
                    { 204, "bj", "Benin" },
                    { 208, "dk", "Denmark" },
                    { 212, "dm", "Dominica" },
                    { 214, "do", "Dominican Republic" },
                    { 218, "ec", "Ecuador" },
                    { 222, "sv", "El Salvador" },
                    { 226, "gq", "Equatorial Guinea" },
                    { 231, "et", "Ethiopia" },
                    { 232, "er", "Eritrea" },
                    { 233, "ee", "Estonia" },
                    { 234, "fo", "Faroe Islands" },
                    { 238, "fk", "Falkland Islands" },
                    { 239, "gs", "South Georgia & South Sandwich Islands" },
                    { 242, "fj", "Fiji" },
                    { 246, "fi", "Finland" },
                    { 248, "ax", "Åland Islands" },
                    { 250, "fr", "France" },
                    { 254, "gf", "French Guiana" },
                    { 258, "pf", "French Polynesia" },
                    { 260, "tf", "French Southern Territories" },
                    { 262, "dj", "Djibouti" },
                    { 266, "ga", "Gabon" },
                    { 268, "ge", "Georgia" },
                    { 270, "gm", "Gambia" },
                    { 275, "ps", "Palestine" },
                    { 276, "de", "Germany" },
                    { 288, "gh", "Ghana" },
                    { 292, "gi", "Gibraltar" },
                    { 296, "ki", "Kiribati" },
                    { 300, "gr", "Greece" },
                    { 304, "gl", "Greenland" },
                    { 308, "gd", "Grenada" },
                    { 312, "gp", "Guadeloupe" },
                    { 316, "gu", "Guam" },
                    { 320, "gt", "Guatemala" },
                    { 324, "gn", "Guinea" },
                    { 328, "gy", "Guyana" },
                    { 332, "ht", "Haiti" },
                    { 334, "hm", "Heard & McDonald Islands" },
                    { 336, "va", "Vatican City" },
                    { 340, "hn", "Honduras" },
                    { 344, "hk", "Hong Kong SAR" },
                    { 348, "hu", "Hungary" },
                    { 352, "is", "Iceland" },
                    { 356, "in", "India" },
                    { 360, "id", "Indonesia" },
                    { 364, "ir", "Iran" },
                    { 368, "iq", "Iraq" },
                    { 372, "ie", "Ireland" },
                    { 376, "il", "Israel" },
                    { 380, "it", "Italy" },
                    { 384, "ci", "Côte d’Ivoire" },
                    { 388, "jm", "Jamaica" },
                    { 392, "jp", "Japan" },
                    { 398, "kz", "Kazakhstan" },
                    { 400, "jo", "Jordan" },
                    { 404, "ke", "Kenya" },
                    { 408, "kp", "North Korea" },
                    { 410, "kr", "South Korea" },
                    { 414, "kw", "Kuwait" },
                    { 417, "kg", "Kyrgyzstan" },
                    { 418, "la", "Laos" },
                    { 422, "lb", "Lebanon" },
                    { 426, "ls", "Lesotho" },
                    { 428, "lv", "Latvia" },
                    { 430, "lr", "Liberia" },
                    { 434, "ly", "Libya" },
                    { 438, "li", "Liechtenstein" },
                    { 440, "lt", "Lithuania" },
                    { 442, "lu", "Luxembourg" },
                    { 446, "mo", "Macao SAR" },
                    { 450, "mg", "Madagascar" },
                    { 454, "mw", "Malawi" },
                    { 458, "my", "Malaysia" },
                    { 462, "mv", "Maldives" },
                    { 466, "ml", "Mali" },
                    { 470, "mt", "Malta" },
                    { 474, "mq", "Martinique" },
                    { 478, "mr", "Mauritania" },
                    { 480, "mu", "Mauritius" },
                    { 484, "mx", "Mexico" },
                    { 492, "mc", "Monaco" },
                    { 496, "mn", "Mongolia" },
                    { 498, "md", "Moldova" },
                    { 499, "me", "Montenegro" },
                    { 500, "ms", "Montserrat" },
                    { 504, "ma", "Morocco" },
                    { 508, "mz", "Mozambique" },
                    { 512, "om", "Oman" },
                    { 516, "na", "Namibia" },
                    { 520, "nr", "Nauru" },
                    { 524, "np", "Nepal" },
                    { 528, "nl", "Netherlands" },
                    { 531, "cw", "Curaçao" },
                    { 533, "aw", "Aruba" },
                    { 534, "sx", "Sint Maarten" },
                    { 535, "bq", "Bonaire, Sint Eustatius and Saba" },
                    { 540, "nc", "New Caledonia" },
                    { 548, "vu", "Vanuatu" },
                    { 554, "nz", "New Zealand" },
                    { 558, "ni", "Nicaragua" },
                    { 562, "ne", "Niger" },
                    { 566, "ng", "Nigeria" },
                    { 570, "nu", "Niue" },
                    { 574, "nf", "Norfolk Island" },
                    { 578, "no", "Norway" },
                    { 580, "mp", "Northern Mariana Islands" },
                    { 581, "um", "U.S. Outlying Islands" },
                    { 583, "fm", "Micronesia" },
                    { 584, "mh", "Marshall Islands" },
                    { 585, "pw", "Palau" },
                    { 586, "pk", "Pakistan" },
                    { 591, "pa", "Panama" },
                    { 598, "pg", "Papua New Guinea" },
                    { 600, "py", "Paraguay" },
                    { 604, "pe", "Peru" },
                    { 608, "ph", "Philippines" },
                    { 612, "pn", "Pitcairn Islands" },
                    { 616, "pl", "Poland" },
                    { 620, "pt", "Portugal" },
                    { 624, "gw", "Guinea-Bissau" },
                    { 626, "tl", "Timor-Leste" },
                    { 630, "pr", "Puerto Rico" },
                    { 634, "qa", "Qatar" },
                    { 638, "re", "Réunion" },
                    { 642, "ro", "Romania" },
                    { 643, "ru", "Russia" },
                    { 646, "rw", "Rwanda" },
                    { 652, "bl", "St. Barthélemy" },
                    { 654, "sh", "St Helena, Ascension, Tristan da Cunha" },
                    { 659, "kn", "St. Kitts & Nevis" },
                    { 660, "ai", "Anguilla" },
                    { 662, "lc", "St. Lucia" },
                    { 663, "mf", "St. Martin" },
                    { 666, "pm", "St. Pierre & Miquelon" },
                    { 670, "vc", "St. Vincent & Grenadines" },
                    { 674, "sm", "San Marino" },
                    { 678, "st", "São Tomé & Príncipe" },
                    { 682, "sa", "Saudi Arabia" },
                    { 686, "sn", "Senegal" },
                    { 688, "rs", "Serbia" },
                    { 690, "sc", "Seychelles" },
                    { 694, "sl", "Sierra Leone" },
                    { 702, "sg", "Singapore" },
                    { 703, "sk", "Slovakia" },
                    { 704, "vn", "Vietnam" },
                    { 705, "si", "Slovenia" },
                    { 706, "so", "Somalia" },
                    { 710, "za", "South Africa" },
                    { 716, "zw", "Zimbabwe" },
                    { 724, "es", "Spain" },
                    { 728, "ss", "South Sudan" },
                    { 729, "sd", "Sudan" },
                    { 732, "eh", "Western Sahara" },
                    { 740, "sr", "Suriname" },
                    { 744, "sj", "Svalbard & Jan Mayen" },
                    { 748, "sz", "Eswatini" },
                    { 752, "se", "Sweden" },
                    { 756, "ch", "Switzerland" },
                    { 760, "sy", "Syria" },
                    { 762, "tj", "Tajikistan" },
                    { 764, "th", "Thailand" },
                    { 768, "tg", "Togo" },
                    { 772, "tk", "Tokelau" },
                    { 776, "to", "Tonga" },
                    { 780, "tt", "Trinidad & Tobago" },
                    { 784, "ae", "United Arab Emirates" },
                    { 788, "tn", "Tunisia" },
                    { 792, "tr", "Türkiye" },
                    { 795, "tm", "Turkmenistan" },
                    { 796, "tc", "Turks & Caicos Islands" },
                    { 798, "tv", "Tuvalu" },
                    { 800, "ug", "Uganda" },
                    { 804, "ua", "Ukraine" },
                    { 807, "mk", "North Macedonia" },
                    { 818, "eg", "Egypt" },
                    { 826, "gb", "United Kingdom" },
                    { 831, "gg", "Guernsey" },
                    { 832, "je", "Jersey" },
                    { 833, "im", "Isle of Man" },
                    { 834, "tz", "Tanzania" },
                    { 840, "us", "United States" },
                    { 850, "vi", "U.S. Virgin Islands" },
                    { 854, "bf", "Burkina Faso" },
                    { 858, "uy", "Uruguay" },
                    { 860, "uz", "Uzbekistan" },
                    { 862, "ve", "Venezuela" },
                    { 876, "wf", "Wallis & Futuna" },
                    { 882, "ws", "Samoa" },
                    { 887, "ye", "Yemen" },
                    { 894, "zm", "Zambia" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Player_NationalityId",
                table: "Player",
                column: "NationalityId");

            migrationBuilder.CreateIndex(
                name: "IX_Country_Code",
                table: "Country",
                column: "Code",
                unique: true);

            // LeagueCountry held only seed data (Poland = 1); in Country, Poland is its ISO numeric code.
            migrationBuilder.Sql("UPDATE \"League\" SET \"CountryId\" = 616 WHERE \"CountryId\" = 1;");

            migrationBuilder.AddForeignKey(
                name: "FK_League_Country_CountryId",
                table: "League",
                column: "CountryId",
                principalTable: "Country",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Player_Country_NationalityId",
                table: "Player",
                column: "NationalityId",
                principalTable: "Country",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_League_Country_CountryId",
                table: "League");

            migrationBuilder.DropForeignKey(
                name: "FK_Player_Country_NationalityId",
                table: "Player");

            migrationBuilder.DropTable(
                name: "Country");

            migrationBuilder.DropIndex(
                name: "IX_Player_NationalityId",
                table: "Player");

            migrationBuilder.DropColumn(
                name: "NationalityId",
                table: "Player");

            migrationBuilder.CreateTable(
                name: "LeagueCountry",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeagueCountry", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "LeagueCountry",
                columns: new[] { "Id", "Code", "Name" },
                values: new object[] { 1, "pl", "Poland" });

            migrationBuilder.CreateIndex(
                name: "IX_LeagueCountry_Code",
                table: "LeagueCountry",
                column: "Code",
                unique: true);

            migrationBuilder.Sql("UPDATE \"League\" SET \"CountryId\" = 1 WHERE \"CountryId\" = 616;");

            migrationBuilder.AddForeignKey(
                name: "FK_League_LeagueCountry_CountryId",
                table: "League",
                column: "CountryId",
                principalTable: "LeagueCountry",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
