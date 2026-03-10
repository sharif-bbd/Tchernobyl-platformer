#import "config.typ": *

#let date = datetime.today().display("[day].[month].[year]")
#show: body => config("GameLab Report", date, body)

#let devs = (
  ("Liam Braun", ("Producer", "Programmer", "Musician")),
  ("Sharif Bouabid", ("Programmer, Level Architect",)),
  ("Finn Friedli", ("Technical Graphic stack","Programmer")),
  ("Peer Scherer", ("Programmer, Visionary",)),
  ("Joël Vögtlin", ("Programmer, Level Designer",)),
  ("Yanik Weilenmann", ("Programmer", "Artist"))
)

#{
  set page(footer: none)

  title_page("Chernobyl: Meltdown Protocol", "Throw precisely. Swing fast. Escape together.", devs)
  
  outline()
  pagebreak()
}

#counter(page).update(1)
#include "ch01-proposal.typ"
#include "ch02-prototype.typ"
#include "ch03-interim.typ"
#include "ch04-playtesting-and-alpha.typ"
#include "ch05-conclusion.typ"
