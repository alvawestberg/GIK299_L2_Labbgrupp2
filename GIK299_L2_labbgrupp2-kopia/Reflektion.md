#Reflektion om arrayer

Vi använder en array med 31 platser eftersom maj har 31 dagar. En temperatur per dag gör att vi kan 
slå upp en dag direkt med dagnummer minus ett. Till exempel ligger temperaturen för 1 maj på index 0.

Om Disa vill analysera flera månader behöver vi också hålla reda på vilken månad varje temperatur hör 
till. Månader har olika antal dagar, så dagnumret räcker inte längre för att hitta rätt temperatur.

En array har en fast längd. Om alla platser är fulla och Disa vill lägga till fler dagar behöver vi 
skapa en större array och kopiera dem tidigare värderna. En lista skulle göra det enklare att lägga 
till mätningar i efterhand. Då kan varje mätning innehålla både ett datum och en temperatur.