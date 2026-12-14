using System.Text;
using FlagHunter.Challenges;

namespace FlagHunter;

// All the challenges are set up here so Game doesn't have to.
public static class ChallengeFactory
{
    public static List<Challenge> CreateAll()
    {
        return new List<Challenge>
        {
            // Crypto
            new CryptoChallenge(
                "Hail Caesar", 100, "DSU{caesar_salad}", CipherType.Caesar,
                new[]
                {
                    "Every letter was moved the same number of spots in the alphabet.",
                    "The flag starts with DSU. How far is G from D?",
                    "Shift every letter back by 3."
                }),

            new CryptoChallenge(
                "All Your Base", 150, "DSU{b4se64_is_not_encrypti0n}", CipherType.Base64,
                new[]
                {
                    "That trailing character is padding. Which encoding uses it?",
                    "It's Base64. Try decoding it (CyberChef works great)."
                }),

            // Web
            new WebChallenge(
                "View Source", 100, "DSU{always_check_the_source}", "http://dsu-portal.local/login",
                new[]
                {
                    "<!DOCTYPE html>",
                    "<html>",
                    "<head><title>Student Portal</title></head>",
                    "<body>",
                    "  <h1>Welcome back!</h1>",
                    "  <form action=\"/login\" method=\"post\">",
                    "    <input name=\"user\" placeholder=\"Username\">",
                    "    <input name=\"pass\" type=\"password\">",
                    "    <!-- TODO remove before launch: DSU{always_check_the_source} -->",
                    "    <button>Log in</button>",
                    "  </form>",
                    "</body>",
                    "</html>"
                },
                new[]
                {
                    "Developers sometimes leave notes they think nobody will see.",
                    "Look for an HTML comment: <!-- ... -->"
                }),

            new WebChallenge(
                "Client-Side Security", 200, "DSU{n3ver_trust_the_client}", "http://dsu-portal.local/admin.js",
                new[]
                {
                    "function checkAdmin(pw) {",
                    "  var a = \"DSU{n3v\";",
                    "  var b = \"_the_cl\";",
                    "  var c = \"er_trust\";",
                    "  var d = \"ient}\";",
                    "  // put it back together in the right order",
                    "  var secret = a + c + b + d;",
                    "  return pw === secret;",
                    "}"
                },
                new[]
                {
                    "The password check runs in the browser, so you can read it.",
                    "Follow the order on the 'var secret' line, not the order they're declared."
                }),

            // Forensics
            new ForensicsChallenge(
                "Needle in a Log", 150, "DSU{gr3p_is_your_friend}", "/var/log/apache2/access.log",
                new[]
                {
                    "10.0.0.14 - - [01/Dec/2026:09:12:01] \"GET / HTTP/1.1\" 200 1043 \"-\" \"Mozilla/5.0\"",
                    "10.0.0.22 - - [01/Dec/2026:09:12:07] \"GET /login HTTP/1.1\" 200 877 \"-\" \"Mozilla/5.0\"",
                    "10.0.0.22 - - [01/Dec/2026:09:12:09] \"POST /login HTTP/1.1\" 302 0 \"-\" \"Mozilla/5.0\"",
                    "10.0.0.31 - - [01/Dec/2026:09:13:44] \"GET /robots.txt HTTP/1.1\" 404 209 \"-\" \"curl/8.4.0\"",
                    "10.0.0.31 - - [01/Dec/2026:09:13:45] \"GET /admin HTTP/1.1\" 403 199 \"-\" \"curl/8.4.0\"",
                    "10.0.0.31 - - [01/Dec/2026:09:13:47] \"GET /admin?debug=1 HTTP/1.1\" 403 199 \"-\" \"DSU{gr3p_is_your_friend}\"",
                    "10.0.0.14 - - [01/Dec/2026:09:14:02] \"GET /grades HTTP/1.1\" 200 5121 \"-\" \"Mozilla/5.0\"",
                    "10.0.0.48 - - [01/Dec/2026:09:15:30] \"GET /favicon.ico HTTP/1.1\" 200 318 \"-\" \"Mozilla/5.0\""
                },
                new[]
                {
                    "One IP is acting a lot more suspicious than the others.",
                    "Look at the last field of each line (the User-Agent)."
                }),

            new ForensicsChallenge(
                "Hex Marks the Spot", 200, "DSU{h3x_t0_ascii}", "suspicious.bin (hex dump)",
                ForensicsChallenge.ToHexDump(BuildSuspiciousFile("DSU{h3x_t0_ascii}")),
                new[]
                {
                    "The first bytes are a PNG file signature, but something is tucked inside.",
                    "Hex 44 53 55 7B is 'DSU{' in ASCII.",
                    "Convert the bytes after 'Comment' from hex to ASCII."
                })
        };
    }

    // Makes a fake PNG file with the flag hidden in a text chunk.
    private static byte[] BuildSuspiciousFile(string flag)
    {
        var bytes = new List<byte> { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
        bytes.AddRange(new byte[] { 0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52 });
        bytes.AddRange(Encoding.ASCII.GetBytes("tEXtComment\0"));
        bytes.AddRange(Encoding.ASCII.GetBytes(flag));
        bytes.AddRange(new byte[] { 0x00, 0x00, 0x00, 0x00, 0x49, 0x45, 0x4E, 0x44, 0xAE, 0x42, 0x60, 0x82 });
        return bytes.ToArray();
    }
}
