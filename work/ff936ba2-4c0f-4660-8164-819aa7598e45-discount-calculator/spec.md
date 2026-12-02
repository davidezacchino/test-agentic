# Specifica

Modificare esclusivamente src/DiscountCalculator.cs, senza aggiungere dipendenze. Validare che l'importo sia non negativo e che la percentuale sia compresa tra 0 e 100 inclusi. Per input validi, applicare lo sconto all'importo e arrotondare il risultato finale a due decimali con MidpointRounding.AwayFromZero.

## Criteri di accettazione

- L'importo zero e le percentuali 0 e 100 sono accettati.
- Un importo negativo o una percentuale inferiore a 0 o superiore a 100 generano ArgumentOutOfRangeException.
- Il risultato è l'importo al netto dello sconto, arrotondato a due decimali; un risultato non arrotondato di 10,005 diventa 10,01.
- L'unico file modificato è src/DiscountCalculator.cs e non vengono aggiunte dipendenze.
- Il runner verifica che la build riesca e che tutti e nove i test passino.
