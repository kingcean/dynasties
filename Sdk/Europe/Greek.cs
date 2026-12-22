namespace Violty.Globalization;

/// <summary>
/// Identifies selected ancient Greek city-states (poleis).
/// </summary>
/// <remarks>
/// The catalog is selective, not a list of all poleis. The dates indicate a period of attestation
/// or prominence, not necessarily foundation, extinction, or continuous independence. Ancient Greek
/// settlements extended outside modern Greece; the Kingdom of Macedon was not a polis.
/// </remarks>
public enum AncientGreekCityStateNames : byte
{
    /// <summary>
    /// Athens (Ἀθῆναι; prominent in the 6th–4th centuries BCE).
    /// </summary>
    Athens = 0x01,
    /// <summary>
    /// Sparta (Σπάρτη; prominent in the 8th–4th centuries BCE).
    /// </summary>
    /// <remarks>Also called Lacedaemon; that name can also refer more broadly to the territory or community.</remarks>
    Sparta = 0x02,
    /// <summary>
    /// Corinth (Κόρινθος; prominent in the 7th–4th centuries BCE).
    /// </summary>
    Corinth = 0x03,
    /// <summary>
    /// Thebes in Boeotia (Θῆβαι; prominent in the 5th–4th centuries BCE).
    /// </summary>
    Thebes = 0x04,
    /// <summary>
    /// Argos (Ἄργος; prominent in the 7th–4th centuries BCE).
    /// </summary>
    Argos = 0x05,
    /// <summary>
    /// Megara (Μέγαρα; prominent in the 7th–4th centuries BCE).
    /// </summary>
    Megara = 0x06,
    /// <summary>
    /// Aegina (Αἴγινα; prominent in the 6th–5th centuries BCE).
    /// </summary>
    Aegina = 0x07,
    /// <summary>
    /// Chalcis in Euboea (Χαλκίς; prominent in the 8th–4th centuries BCE).
    /// </summary>
    Chalcis = 0x08,
    /// <summary>
    /// Eretria in Euboea (Ἐρέτρια; prominent in the 8th–4th centuries BCE).
    /// </summary>
    Eretria = 0x09,
    /// <summary>
    /// Miletus in Asia Minor (Μίλητος; prominent in the 7th–5th centuries BCE).
    /// </summary>
    Miletus = 0x0A,
    /// <summary>
    /// Ephesus in Asia Minor (Ἔφεσος; prominent in the 6th–4th centuries BCE).
    /// </summary>
    Ephesus = 0x0B,
    /// <summary>
    /// Byzantium on the Bosporus (Βυζάντιον; founded traditionally in the 7th century BCE).
    /// </summary>
    Byzantium = 0x0C,
    /// <summary>
    /// Syracuse in Sicily (Συράκουσαι; founded traditionally in 734/733 BCE).
    /// </summary>
    Syracuse = 0x0D,
    /// <summary>
    /// Taras in southern Italy (Τάρας; founded traditionally in the late 8th century BCE).
    /// </summary>
    Taras = 0x0E,
    /// <summary>
    /// Massalia in southern Gaul (Μασσαλία; founded around 600 BCE).
    /// </summary>
    Massalia = 0x0F,
    /// <summary>
    /// Rhodes (Ῥόδος; founded in 408/407 BCE by the union of three island communities).
    /// </summary>
    Rhodes = 0x10,

    /// <summary>
    /// Sicyon in the Peloponnese (Σικυών; prominent in the 7th–4th centuries BCE).
    /// </summary>
    Sicyon = 0x11,
    /// <summary>
    /// Phlius in the Peloponnese (Φλιοῦς; attested in the 5th–4th centuries BCE).
    /// </summary>
    Phlius = 0x12,
    /// <summary>
    /// Epidaurus in Argolis (Ἐπίδαυρος; prominent in the 6th–4th centuries BCE).
    /// </summary>
    Epidaurus = 0x13,
    /// <summary>
    /// Troezen in Argolis (Τροιζήν; attested in the 5th–4th centuries BCE).
    /// </summary>
    Troezen = 0x14,
    /// <summary>
    /// Hermione in Argolis (Ἑρμιών; attested in the 5th–4th centuries BCE).
    /// </summary>
    Hermione = 0x15,
    /// <summary>
    /// Tiryns in Argolis (Τίρυνς; a polis in the archaic period, before absorption by Argos in the 5th century BCE).
    /// </summary>
    Tiryns = 0x16,
    /// <summary>
    /// Mycenae in Argolis (Μυκῆναι; a polis in the archaic period, before destruction by Argos in the 5th century BCE).
    /// </summary>
    Mycenae = 0x17,
    /// <summary>
    /// Mantinea in Arcadia (Μαντίνεια; prominent in the 5th–4th centuries BCE).
    /// </summary>
    Mantinea = 0x18,
    /// <summary>
    /// Tegea in Arcadia (Τεγέα; prominent in the 6th–4th centuries BCE).
    /// </summary>
    Tegea = 0x19,
    /// <summary>
    /// Orchomenus in Arcadia (Ὀρχομενός; attested in the 5th–4th centuries BCE).
    /// </summary>
    OrchomenusArcadia = 0x1A,
    /// <summary>
    /// Megalopolis in Arcadia (Μεγάλη Πόλις; founded in the 4th century BCE).
    /// </summary>
    Megalopolis = 0x1B,
    /// <summary>
    /// Elis in the Peloponnese (Ἦλις; prominent in the 5th–4th centuries BCE).
    /// </summary>
    Elis = 0x1C,
    /// <summary>
    /// Messene in Messenia (Μεσσήνη; founded in 369 BCE).
    /// </summary>
    Messene = 0x1D,
    /// <summary>
    /// Patrae in Achaea (Πάτραι; attested in the 5th–4th centuries BCE).
    /// </summary>
    Patrae = 0x1E,
    /// <summary>
    /// Aegium in Achaea (Αἴγιον; attested in the 5th–4th centuries BCE).
    /// </summary>
    Aegium = 0x1F,
    /// <summary>
    /// Dyme in Achaea (Δύμη; attested in the 5th–4th centuries BCE).
    /// </summary>
    Dyme = 0x20,
    /// <summary>
    /// Pellene in Achaea (Πελλήνη; attested in the 5th–4th centuries BCE).
    /// </summary>
    Pellene = 0x21,
    /// <summary>
    /// Aegira in Achaea (Αἴγειρα; attested in the classical period, 5th–4th centuries BCE).
    /// </summary>
    Aegira = 0x22,
    /// <summary>
    /// Helice in Achaea (Ἑλίκη; destroyed by an earthquake in 373 BCE).
    /// </summary>
    Helice = 0x23,
    /// <summary>
    /// Plataea in Boeotia (Πλάταια; prominent in the 5th–4th centuries BCE).
    /// </summary>
    Plataea = 0x24,
    /// <summary>
    /// Thespiae in Boeotia (Θεσπιαί; prominent in the 5th–4th centuries BCE).
    /// </summary>
    Thespiae = 0x25,
    /// <summary>
    /// Tanagra in Boeotia (Τάναγρα; prominent in the 5th–4th centuries BCE).
    /// </summary>
    Tanagra = 0x26,
    /// <summary>
    /// Orchomenus in Boeotia (Ὀρχομενός; prominent in the 5th–4th centuries BCE).
    /// </summary>
    OrchomenusBoeotia = 0x27,
    /// <summary>
    /// Haliartus in Boeotia (Ἁλίαρτος; attested in the 5th–4th centuries BCE).
    /// </summary>
    Haliartus = 0x28,
    /// <summary>
    /// Coronea in Boeotia (Κορώνεια; attested in the 5th–4th centuries BCE).
    /// </summary>
    Coronea = 0x29,
    /// <summary>
    /// Chaeronea in Boeotia (Χαιρώνεια; prominent in the 4th century BCE).
    /// </summary>
    Chaeronea = 0x2A,
    /// <summary>
    /// Lebadea in Boeotia (Λεβάδεια; attested in the 5th–4th centuries BCE).
    /// </summary>
    Lebadea = 0x2B,
    /// <summary>
    /// Delphi in Phocis (Δελφοί; prominent in the 6th–4th centuries BCE).
    /// </summary>
    Delphi = 0x2C,
    /// <summary>
    /// Elatea in Phocis (Ἐλάτεια; attested in the 5th–4th centuries BCE).
    /// </summary>
    Elatea = 0x2D,
    /// <summary>
    /// Amphissa in Ozolian Locris (Ἄμφισσα; prominent in the 4th century BCE).
    /// </summary>
    Amphissa = 0x2E,
    /// <summary>
    /// Naupactus in Locris (Ναύπακτος; attested in the 5th–4th centuries BCE).
    /// </summary>
    Naupactus = 0x2F,
    /// <summary>
    /// Lamia in Malis (Λαμία; prominent in the 4th century BCE).
    /// </summary>
    Lamia = 0x30,
    /// <summary>
    /// Larissa in Thessaly (Λάρισα; prominent in the 5th–4th centuries BCE).
    /// </summary>
    LarissaThessaly = 0x31,
    /// <summary>
    /// Pherae in Thessaly (Φεραί; prominent in the 5th–4th centuries BCE).
    /// </summary>
    Pherae = 0x32,
    /// <summary>
    /// Pharsalus in Thessaly (Φάρσαλος; attested in the 5th–4th centuries BCE).
    /// </summary>
    Pharsalus = 0x33,
    /// <summary>
    /// Tricca in Thessaly (Τρίκκη; attested in the classical period, 5th–4th centuries BCE).
    /// </summary>
    Tricca = 0x34,
    /// <summary>
    /// Ambracia in Epirus (Ἀμβρακία; founded around the late 7th century BCE).
    /// </summary>
    Ambracia = 0x35,
    /// <summary>
    /// Corcyra on Corfu (Κόρκυρα; prominent in the 6th–4th centuries BCE).
    /// </summary>
    Corcyra = 0x36,
    /// <summary>
    /// Leucas on the Ionian coast (Λευκάς; prominent in the 5th–4th centuries BCE).
    /// </summary>
    Leucas = 0x37,
    /// <summary>
    /// Zacynthus in the Ionian Sea (Ζάκυνθος; attested in the 5th–4th centuries BCE).
    /// </summary>
    Zacynthus = 0x38,
    /// <summary>
    /// Olynthus in Chalcidice (Ὄλυνθος; prominent in the 5th–4th centuries BCE, destroyed in 348 BCE).
    /// </summary>
    Olynthus = 0x39,
    /// <summary>
    /// Potidaea in Chalcidice (Ποτίδαια; prominent in the 5th–4th centuries BCE).
    /// </summary>
    Potidaea = 0x3A,
    /// <summary>
    /// Acanthus in Chalcidice (Ἄκανθος; attested in the 5th–4th centuries BCE).
    /// </summary>
    Acanthus = 0x3B,
    /// <summary>
    /// Stagira in Chalcidice (Στάγειρα; attested in the 5th–4th centuries BCE).
    /// </summary>
    Stagira = 0x3C,
    /// <summary>
    /// Amphipolis near the Strymon (Ἀμφίπολις; founded by Athens in 437 BCE).
    /// </summary>
    Amphipolis = 0x3D,
    /// <summary>
    /// Abdera in Thrace (Ἄβδηρα; prominent in the 5th–4th centuries BCE).
    /// </summary>
    AbderaThrace = 0x3E,
    /// <summary>
    /// Maroneia in Thrace (Μαρώνεια; attested in the 5th–4th centuries BCE).
    /// </summary>
    Maroneia = 0x3F,
    /// <summary>
    /// Aenus in Thrace (Αἶνος; attested in the 5th–4th centuries BCE).
    /// </summary>
    Aenus = 0x40,
    /// <summary>
    /// Chios on its namesake island (Χίος; prominent in the 6th–4th centuries BCE).
    /// </summary>
    Chios = 0x41,
    /// <summary>
    /// Samos on its namesake island (Σάμος; prominent in the 6th–4th centuries BCE).
    /// </summary>
    Samos = 0x42,
    /// <summary>
    /// Mytilene on Lesbos (Μυτιλήνη; prominent in the 6th–4th centuries BCE).
    /// </summary>
    Mytilene = 0x43,
    /// <summary>
    /// Methymna on Lesbos (Μήθυμνα; attested in the 5th–4th centuries BCE).
    /// </summary>
    Methymna = 0x44,
    /// <summary>
    /// Thasos on its namesake island (Θάσος; prominent in the 6th–4th centuries BCE).
    /// </summary>
    Thasos = 0x45,
    /// <summary>
    /// Naxos in the Cyclades (Νάξος; prominent in the 6th–4th centuries BCE).
    /// </summary>
    NaxosCyclades = 0x46,
    /// <summary>
    /// Paros in the Cyclades (Πάρος; prominent in the 7th–4th centuries BCE).
    /// </summary>
    Paros = 0x47,
    /// <summary>
    /// Andros in the Cyclades (Ἄνδρος; attested in the 5th–4th centuries BCE).
    /// </summary>
    Andros = 0x48,
    /// <summary>
    /// Tenos in the Cyclades (Τῆνος; attested in the 5th–4th centuries BCE).
    /// </summary>
    Tenos = 0x49,
    /// <summary>
    /// Melos in the Cyclades (Μῆλος; prominent in the 5th century BCE).
    /// </summary>
    Melos = 0x4A,
    /// <summary>
    /// Thera in the Aegean (Θήρα; prominent in the 7th–4th centuries BCE).
    /// </summary>
    Thera = 0x4B,
    /// <summary>
    /// Kos on its namesake island (Κῶς; prominent in the 4th century BCE).
    /// </summary>
    Kos = 0x4C,
    /// <summary>
    /// Lindos on Rhodes (Λίνδος; prominent in the 6th–5th centuries BCE).
    /// </summary>
    Lindos = 0x4D,
    /// <summary>
    /// Ialysos on Rhodes (Ἰάλυσος; attested in the 5th century BCE).
    /// </summary>
    Ialysos = 0x4E,
    /// <summary>
    /// Kamiros on Rhodes (Κάμειρος; attested in the 5th century BCE).
    /// </summary>
    Kamiros = 0x4F,
    /// <summary>
    /// Gortyn on Crete (Γόρτυνα; prominent in the 5th–4th centuries BCE).
    /// </summary>
    Gortyn = 0x50,
    /// <summary>
    /// Knossos on Crete (Κνωσός; a polis in the 5th–4th centuries BCE).
    /// </summary>
    Knossos = 0x51,
    /// <summary>
    /// Lyttos on Crete (Λύττος; attested in the 5th–4th centuries BCE).
    /// </summary>
    Lyttos = 0x52,
    /// <summary>
    /// Phaistos on Crete (Φαιστός; a polis in the classical period, 5th–4th centuries BCE).
    /// </summary>
    Phaistos = 0x53,
    /// <summary>
    /// Cydonia on Crete (Κυδωνία; prominent in the 5th–4th centuries BCE).
    /// </summary>
    Cydonia = 0x54,
    /// <summary>
    /// Priene in Ionia (Πριήνη; prominent in the 5th–4th centuries BCE).
    /// </summary>
    Priene = 0x55,
    /// <summary>
    /// Myus in Ionia (Μυοῦς; attested in the 6th–5th centuries BCE).
    /// </summary>
    Myus = 0x56,
    /// <summary>
    /// Colophon in Ionia (Κολοφών; prominent in the 7th–5th centuries BCE).
    /// </summary>
    Colophon = 0x57,
    /// <summary>
    /// Lebedos in Ionia (Λέβεδος; attested in the 6th–4th centuries BCE).
    /// </summary>
    Lebedos = 0x58,
    /// <summary>
    /// Teos in Ionia (Τέως; prominent in the 6th–5th centuries BCE).
    /// </summary>
    Teos = 0x59,
    /// <summary>
    /// Erythrae in Ionia (Ἐρυθραί; attested in the 6th–4th centuries BCE).
    /// </summary>
    Erythrae = 0x5A,
    /// <summary>
    /// Clazomenae in Ionia (Κλαζομεναί; prominent in the 6th–4th centuries BCE).
    /// </summary>
    Clazomenae = 0x5B,
    /// <summary>
    /// Phocaea in Ionia (Φώκαια; prominent in the 6th–5th centuries BCE).
    /// </summary>
    Phocaea = 0x5C,
    /// <summary>
    /// Smyrna on the Aegean coast of Asia Minor (Σμύρνη; prominent in the 7th–4th centuries BCE).
    /// </summary>
    Smyrna = 0x5D,
    /// <summary>
    /// Cyme in Aeolis (Κύμη; attested in the 6th–4th centuries BCE).
    /// </summary>
    CymeAeolis = 0x5E,
    /// <summary>
    /// Halicarnassus in Caria (Ἁλικαρνασσός; prominent in the 5th–4th centuries BCE).
    /// </summary>
    Halicarnassus = 0x5F,
    /// <summary>
    /// Cnidus in Caria (Κνίδος; prominent in the 6th–4th centuries BCE).
    /// </summary>
    Cnidus = 0x60,
    /// <summary>
    /// Abydos on the Hellespont (Ἄβυδος; prominent in the 5th–4th centuries BCE).
    /// </summary>
    Abydos = 0x61,
    /// <summary>
    /// Cyzicus on the Propontis (Κύζικος; prominent in the 5th–4th centuries BCE).
    /// </summary>
    Cyzicus = 0x62,
    /// <summary>
    /// Chalcedon on the Bosporus (Χαλκηδών; prominent in the 5th–4th centuries BCE).
    /// </summary>
    Chalcedon = 0x63,
    /// <summary>
    /// Sinope on the Black Sea (Σινώπη; prominent in the 6th–4th centuries BCE).
    /// </summary>
    Sinope = 0x64,
    /// <summary>
    /// Trapezus on the Black Sea (Τραπεζοῦς; attested in the 5th–4th centuries BCE).
    /// </summary>
    Trapezus = 0x65,
    /// <summary>
    /// Heraclea Pontica on the Black Sea (Ἡράκλεια Ποντική; founded in the 6th century BCE).
    /// </summary>
    HeracleaPontica = 0x66,
    /// <summary>
    /// Olbia on the northern Black Sea (Ὀλβία; founded in the 6th century BCE).
    /// </summary>
    OlbiaPontica = 0x67,
    /// <summary>
    /// Panticapaeum on the Cimmerian Bosporus (Παντικάπαιον; prominent in the 5th–4th centuries BCE).
    /// </summary>
    Panticapaeum = 0x68,
    /// <summary>
    /// Chersonesus in Crimea (Χερσόνησος; founded in the 5th century BCE).
    /// </summary>
    ChersonesusTaurica = 0x69,
    /// <summary>
    /// Apollonia Pontica on the Black Sea (Ἀπολλωνία Ποντική; founded in the 7th–6th centuries BCE).
    /// </summary>
    ApolloniaPontica = 0x6A,
    /// <summary>
    /// Cumae in Campania (Κύμη; founded in the 8th century BCE).
    /// </summary>
    Cumae = 0x6B,
    /// <summary>
    /// Neapolis in Campania (Νεάπολις; founded in the 6th–5th centuries BCE).
    /// </summary>
    NeapolisCampania = 0x6C,
    /// <summary>
    /// Rhegium in southern Italy (Ῥήγιον; founded in the 8th century BCE).
    /// </summary>
    Rhegium = 0x6D,
    /// <summary>
    /// Croton in southern Italy (Κρότων; founded in the 8th century BCE).
    /// </summary>
    Croton = 0x6E,
    /// <summary>
    /// Sybaris in southern Italy (Σύβαρις; destroyed in 510 BCE).
    /// </summary>
    Sybaris = 0x6F,
    /// <summary>
    /// Thurii in southern Italy (Θούριοι; founded in 444/443 BCE near the former Sybaris).
    /// </summary>
    /// <remarks>Its foundation involved new settlers; it is not treated as merely a rename of Sybaris.</remarks>
    Thurii = 0x70,
    /// <summary>
    /// Metapontum in southern Italy (Μεταπόντιον; prominent in the 6th–5th centuries BCE).
    /// </summary>
    Metapontum = 0x71,
    /// <summary>
    /// Locri Epizephyrii in southern Italy (Λοκροὶ Ἐπιζεφύριοι; prominent in the 6th–5th centuries BCE).
    /// </summary>
    Locri = 0x72,
    /// <summary>
    /// Elea in southern Italy (Ἐλέα; founded in the 6th century BCE).
    /// </summary>
    /// <remarks>Its Roman name was Velia; this entry identifies the Greek polis, not a separate Roman municipality.</remarks>
    Elea = 0x73,
    /// <summary>
    /// Poseidonia in southern Italy (Ποσειδωνία; prominent in the 6th–5th centuries BCE).
    /// </summary>
    /// <remarks>Later known as Paestum; political control and institutions changed after the Greek period.</remarks>
    Poseidonia = 0x74,
    /// <summary>
    /// Heraclea in Lucania (Ἡράκλεια; founded in the 5th century BCE).
    /// </summary>
    HeracleaLucania = 0x75,
    /// <summary>
    /// Caulonia in southern Italy (Καυλωνία; prominent in the 6th–4th centuries BCE).
    /// </summary>
    Caulonia = 0x76,
    /// <summary>
    /// Akragas in Sicily (Ἀκράγας; founded in the 6th century BCE).
    /// </summary>
    /// <remarks>Also called Agrigentum in Latin; the entry refers to its Greek polis period.</remarks>
    Akragas = 0x77,
    /// <summary>
    /// Gela in Sicily (Γέλα; founded in the 7th century BCE).
    /// </summary>
    Gela = 0x78,
    /// <summary>
    /// Selinus in Sicily (Σελινοῦς; founded in the 7th century BCE).
    /// </summary>
    Selinus = 0x79,
    /// <summary>
    /// Himera in Sicily (Ἱμέρα; destroyed in 409 BCE).
    /// </summary>
    Himera = 0x7A,
    /// <summary>
    /// Naxos in Sicily (Νάξος; founded in 734/733 BCE).
    /// </summary>
    NaxosSicily = 0x7B,
    /// <summary>
    /// Catana in Sicily (Κατάνη; founded in the 8th century BCE).
    /// </summary>
    Catana = 0x7C,
    /// <summary>
    /// Leontini in Sicily (Λεοντῖνοι; founded in the 8th century BCE).
    /// </summary>
    Leontini = 0x7D,
    /// <summary>
    /// Megara Hyblaea in Sicily (Μέγαρα Ὑβλαία; founded in the 8th century BCE).
    /// </summary>
    MegaraHyblaea = 0x7E,
    /// <summary>
    /// Camarina in Sicily (Καμάρινα; founded in the 6th century BCE).
    /// </summary>
    Camarina = 0x7F,
    /// <summary>
    /// Messana in Sicily (Μεσσήνη / Μεσσάνα; prominent in the 5th century BCE).
    /// </summary>
    /// <remarks>Earlier called Zancle; the early fifth-century change of name accompanied changes in rulers and settlers.</remarks>
    Messana = 0x80,
    /// <summary>
    /// Akrai in Sicily (Ἄκραι; founded in the 7th century BCE).
    /// </summary>
    Akrai = 0x81,
    /// <summary>
    /// Cyrene in North Africa (Κυρήνη; founded in the 7th century BCE).
    /// </summary>
    Cyrene = 0x82,
    /// <summary>
    /// Barca in Cyrenaica (Βάρκη; founded in the 6th century BCE).
    /// </summary>
    Barca = 0x83,
    /// <summary>
    /// Emporion in Iberia (Ἐμπόριον; founded in the 6th century BCE).
    /// </summary>
    Emporion = 0x84,
    /// <summary>
    /// Alalia on Corsica (Ἀλαλίη; founded in the 6th century BCE).
    /// </summary>
    Alalia = 0x85,
    /// <summary>
    /// Apollonia in Illyria (Ἀπολλωνία; founded in the 7th–6th centuries BCE).
    /// </summary>
    ApolloniaIllyria = 0x86,
    /// <summary>
    /// Epidamnus on the Adriatic (Ἐπίδαμνος; prominent in the 5th–4th centuries BCE).
    /// </summary>
    /// <remarks>Also known as Dyrrachium in later antiquity; Roman rule brought institutional changes.</remarks>
    Epidamnus = 0x87,
    /// <summary>
    /// Salamis on Cyprus (Σαλαμίς; prominent in the 6th–4th centuries BCE).
    /// </summary>
    SalamisCyprus = 0x88,
    /// <summary>
    /// Soli on Cyprus (Σόλοι; attested in the 6th–4th centuries BCE).
    /// </summary>
    SoliCyprus = 0x89,
    /// <summary>
    /// Kourion on Cyprus (Κούριον; attested in the 5th–4th centuries BCE).
    /// </summary>
    Kourion = 0x8A,
    /// <summary>
    /// Bura in Achaea (Βοῦρα; destroyed by an earthquake in 373 BCE and subsequently rebuilt).
    /// </summary>
    Bura = 0x8B,
    /// <summary>
    /// Delos in the Cyclades (Δῆλος; prominent in the 5th–4th centuries BCE).
    /// </summary>
    Delos = 0x8C,
    /// <summary>
    /// Selymbria on the Propontis (Σηλυμβρία; attested in the 5th–4th centuries BCE).
    /// </summary>
    Selymbria = 0x8D,
    /// <summary>
    /// Perinthus on the Propontis (Πέρινθος; attested in the 5th–4th centuries BCE).
    /// </summary>
    Perinthus = 0x8E,
    /// <summary>
    /// Lampsacus on the Hellespont (Λάμψακος; prominent in the 5th–4th centuries BCE).
    /// </summary>
    Lampsacus = 0x8F,
    /// <summary>
    /// Myrina in Aeolis (Μύρινα; attested in the 5th–4th centuries BCE).
    /// </summary>
    MyrinaAeolis = 0x90,
}
