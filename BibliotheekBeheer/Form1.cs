using System.Xml.Linq;

namespace BibliotheekBeheer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            XDocument document = XDocument.Load("C:\\Users\\kythana.mertens\\OneDrive - College O.-L.-V.-ten-Doorn\\2026-2027\\applicaties ontwikkelen\\OefeningStudie\\BibliotheekBeheer\\boeken.xml");

            foreach (XElement boek in document.Root.Elements("boek"))
            {
                string titel = boek.Element("titel").Value;
                string auteur = boek.Element("auteur").Value;
                string jaar = boek.Element("jaar").Value;

                lbBoek.Items.Add(titel + " - " + auteur + " (" + jaar + ")");
            }
        }

        private void btnZoeken_Click(object sender, EventArgs e)
        {
            XDocument document = XDocument.Load("C:\\Users\\kythana.mertens\\OneDrive - College O.-L.-V.-ten-Doorn\\2026-2027\\applicaties ontwikkelen\\OefeningStudie\\BibliotheekBeheer\\boeken.xml");

            lblBoek.Text = "";
            lbAuteur.Text = "Boek niet gevonden";

            foreach (XElement boek in document.Root.Elements("boek"))
            {
                if (boek.Attribute("id").Value == tbBoek.Text)
                {
                    lblBoek.Text = boek.Element("titel").Value;
                    lbAuteur.Text = boek.Element("auteur").Value;
                }
            }
        }

        private void btnBeschikbaar_Click(object sender, EventArgs e)
        {
            XDocument document = XDocument.Load("C:\\Users\\kythana.mertens\\OneDrive - College O.-L.-V.-ten-Doorn\\2026-2027\\applicaties ontwikkelen\\OefeningStudie\\BibliotheekBeheer\\boeken.xml");

            lbBoek.Items.Clear();

            foreach (XElement boek in document.Root.Elements("boek"))
            {
                if (boek.Element("beschikbaar").Value == "true")
                {
                    string titel = boek.Element("titel").Value;
                    string auteur = boek.Element("auteur").Value;

                    lbBoek.Items.Add(titel + " - " + auteur);
                }
            }
        }
        private void btnTellen_Click(object sender, EventArgs e)
        {
            int aantal = TelBoeken();

            lbAantal.Text = aantal.ToString();
        }
        

        private int TelBoeken()
        {
            XDocument document = XDocument.Load("Boeken.xml");

            int teller = 0;

            foreach (XElement boek in document.Root.Elements("boek"))
            {
                teller++;
            }

            return teller;
        }
    }
}
