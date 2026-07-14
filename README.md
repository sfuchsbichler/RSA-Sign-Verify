# RSA Sign & Verify

Zwei zusammengehörige Konsolenanwendungen (C#) zur Demonstration digitaler Signaturen mit RSA: Ein Programm signiert eine Nachricht mit einem privaten Schlüssel, das andere verifiziert die Signatur mit dem passenden öffentlichen Schlüssel.

## Funktionsweise

1. **RSASign** erzeugt beim Start ein neues RSA-Schlüsselpaar (öffentlicher + privater Schlüssel), signiert eine Testnachricht mit dem privaten Schlüssel (Hash-Algorithmus: SHA-256) und speichert sowohl den öffentlichen Schlüssel (`pubkey.txt`) als auch die erzeugte Signatur (`signature.txt`) als Dateien ab.
2. **RSAVerify** liest den öffentlichen Schlüssel sowie die Signatur aus diesen Dateien ein und prüft, ob die Signatur zur (identischen) Testnachricht passt. Das Ergebnis (`true`/`false`) wird in der Konsole ausgegeben.

Damit wird das Grundprinzip digitaler Signaturen gezeigt: Nur wer den privaten Schlüssel besitzt, kann eine gültige Signatur erzeugen – jeder mit dem öffentlichen Schlüssel kann sie jedoch verifizieren, ohne den privaten Schlüssel zu kennen. So lässt sich sicherstellen, dass eine Nachricht wirklich vom angegebenen Absender stammt und nicht verändert wurde.

## Technologien

- C# (.NET, Konsolenanwendung)
- `RSACryptoServiceProvider` für asymmetrische Verschlüsselung (RSA)
- SHA-256 als Hash-Algorithmus für die Signatur

## Voraussetzung zum Ausführen

Beide Projekte müssen im selben übergeordneten Solution-Ordner liegen (`RSASign` und `RSAVerify` nebeneinander), da `RSAVerify` die von `RSASign` erzeugten Dateien (`pubkey.txt`, `signature.txt`) über einen relativen Pfad einliest.

## Ausführen

1. Beide Projekte in Visual Studio öffnen (idealerweise als gemeinsame Solution)
2. Zuerst **RSASign** starten (F5) – erzeugt Schlüsselpaar, signiert die Testnachricht und legt `pubkey.txt` sowie `signature.txt` im Ausgabeordner ab
3. Danach **RSAVerify** starten – liest die erzeugten Dateien ein und gibt aus, ob die Signatur gültig ist

## Was ich dabei gelernt habe

- Grundprinzip asymmetrischer Verschlüsselung: Unterschied zwischen öffentlichem und privatem Schlüssel
- Erzeugen und Prüfen digitaler Signaturen mit RSA und SHA-256
- Datenaustausch zwischen zwei unabhängigen Programmen über Dateien
