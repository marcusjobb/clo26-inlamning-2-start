# Peer review-logg

> Den här filen ligger i **gruppens** repo och uppdateras under hela testningen och granskningen.
> Allt som krånglar ska in här, även det som verkar litet: glitchar, quirks, buggar, verktygsproblem och allt som tog tid att lösa.
> Den som hittar något skriver in det. Den som fixar det skriver in hur det lösts. Ingen fix är klar förrän den står här.

---

## Granskning

| Fält | Värde |
|------|-------|
| Granskad grupp (ni) | |
| Granskare (grupp, personer) | |
| Datum för granskningen | |
| Granskaren har bjudits in som medarbetare (ja/nej) | |
| Granskningen klar och godkänd av den granskade gruppen (ja/nej, datum) | |

**Regel:** en annan grupp måste granska det slutliga resultatet. Två grupper får inte granska varandra.

---

## Ärenden

Ett ärende per problem. Ett nytt ärende för varje nytt problem. Numrera i ordning: `P1`, `P2`, `P3` och så vidare.

| ID | Datum | Typ | Vem hittade | Vad hände (steg för steg) | Förväntat | Status | Hur löstes det |
|----|-------|-----|-------------|---------------------------|-----------|--------|----------------|

| P1 | | glitch / quirk / bugg / krångel | | | | öppen / löst / accepterat | |
P1, bugg: 2026-11-27, Martin, Bortagna fält från Chef användes fortfarande i kod så bygget misslyckades.Löst. Skapade en ny branch och tog bort kod som refererade till de gamla fälten, sen mergade nya branchen med main och skapade en pull request som granskades av Raman. 
P2, krångel, 2026-11-27, krångel Råkade först av misstag skapa en pull request på Marcus orginal repo, då github väljer basrepot som default, men stängde sen requesten. Löst.
P4. 2026-12-03. Krångel. Martin. PR skapades ännu en gång mot marcus repo. löst. stängdes direkt.
**Typer:**
- **Glitch:** något som bara händer ibland.
- **Quirk:** något som fungerar men oväntat, eller som inte borde vara så.
- **Bugg:** något som är fel enligt kraven.
- **Krångel:** verktyg, installation, inloggning, Git, databas, miljö. Även sådant som inte är kodens fel men tog tid.


---

## Detaljer per ärende

Kopiera blocket nedan för varje ärende. Fyll i så mycket som ni kan. Ett kort svar är bättre än ingen logg.

### P1: rubrik

- **Typ:**
- **Hittad av:**
- **Datum:**
- **Steg för att återskapa:**
- **Förväntat:**
- **Faktiskt:**
- **Fel-meddelande (om något):**
- **Orsak (om ni vet den):**
- **Åtgärd:** vad ni ändrade, och i vilken commit (hash eller länk).
- **Verifierad av:** vem som kontrollerade att det fungerar, och hur.
- **Status:** öppen / löst / accepterat (och varför, om accepterat).

---

## Sammanfattning

- Antal ärenden totalt:
- Antal lösta:
- Antal accepterade (kvar, med motivering):
- Vad tog längst tid, och vad skulle ni göra annorlunda nästa gång:
