# Specifica

Modificare esclusivamente src/DiscountCalculator.cs, senza aggiungere dipendenze. Validare l’importo e la percentuale, applicare lo sconto all’importo e arrotondare il risultato a due decimali con MidpointRounding.AwayFromZero.

## Criteri di accettazione

- Un importo pari a zero o positivo è accettato; un importo negativo genera ArgumentOutOfRangeException.
- Una percentuale compresa tra 0 e 100, estremi inclusi, è accettata; una percentuale fuori da questo intervallo genera ArgumentOutOfRangeException.
- Per input validi, il risultato è l’importo al netto dello sconto, arrotondato a due decimali con MidpointRounding.AwayFromZero.
- L’unico file modificato è src/DiscountCalculator.cs e non vengono aggiunte dipendenze.
- Il runner compila la fixture .NET Framework 4.8 e tutti e nove i test passano.
