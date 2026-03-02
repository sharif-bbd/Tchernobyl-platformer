#let note(content) = box(
  stroke: (left: 2pt + luma(50%)),
  inset: (left: 2mm, y: 1mm),
  text(size: 12pt, fill: luma(20), style: "italic", content)
)

#let important(content) = box(
  stroke: (left: 2pt + oklch(80%, 0.2, 100deg)),
  inset: (left: 2mm, y: 1mm),
  text(size: 12pt, fill: luma(20), style: "italic", weight: 500, content)
)

#let todo(content) = box(
  width: 100%,
  stroke: (2pt + oklch(30%, 0.2, 20deg)),
  inset: 2mm,
  align(center, text(size: 12pt, weight: "bold", "TODO: " + content))
)

#let config(title, date, body) = {
  // General settings
  set document(author: ("GameLab Team \"Historic Places And Events\""), title: title)
  set page(numbering: "1", number-align: center)
  set par(
    justify: true,
    spacing: 1.25em,
    leading: 0.75em
  )
  set text(
    font: "Barlow",
    size: 12pt,
    hyphenate: true
  )
  set page(
    paper: "a4",
    header: stack(
      spacing: 0.8em,
      [
      #table(
        stroke: none,
        columns: (0.5fr, 1fr, 0.5fr),
        inset: 0pt,
        align: (left, center, right),
        [#title], [], [#date]
      )
      ],
      line(length: 100%)
    ),
    footer: [
      #line(length: 100%)
      #context { align(center, counter(page).display("1")) }
    ],
    margin: (x: 2cm, y: 3cm)
  )

  // Headings

  set heading(numbering: "1.1.1")

  show heading.where(level: 1): it => {
    if it.numbering == none { return text(size: 30pt, it.body) + v(1em) }
    pagebreak(weak: true) + {
      show: grid.with(
        columns: 1fr,
        rows: 7cm,
      )
  
      place(top + right, {
        set text(size: 80pt, weight: "bold")
        v(1.5cm) + counter(heading).display()
      })
      place(bottom + left, {
        set text(size: 30pt)
        it.body + v(1cm)
      })
    }
  }

  show heading.where(level: 2): it => block[
    #set text(18pt, weight: 600)
    #it
    #v(3mm)
  ]

  show heading.where(level: 3): it => block[
    #set text(16pt, weight: 500)
    #it
  ]

  show heading.where(level: 4): it => block[
    #set text(14pt, weight: 500)
    #it.body
  ]

  // Various

  set table(
    inset: 3mm,
    stroke: 1pt + luma(40%)
  )

  show link: it => {
    set text(fill: rgb("#0000EE"))
    it
  }

  show raw: code => {
    set text(ligatures: false)
    code
  }

  set outline(depth: 3)

  body
}

#let title_page(game_name, tagline, devs) = grid(
  columns: (2fr, 1fr, 2fr),
  rows: (auto, 5cm, 1fr, auto),
  align: horizon,
  image("figures/ETH_logo.svg", height: 2.5cm),
  [],
  image("figures/GPL_logo.png"),
  grid.cell(colspan: 3, align(center, [
    #text(size: 30pt, weight: 700, game_name)
    #v(-5mm)
    #text(size: 18pt, weight: 600, tagline)
  ])),
  grid.cell(colspan: 3, image("figures/teaser_placeholder.png")),
  grid.cell(colspan: 3, /*note[
    Note: Each member should be assigned one or several roles according to the preferences and skills. Respect these two rules:
    1. Everyone is a Game Designer
    2. There is one Producer.
  ] +*/ grid(
    columns: 1,
    row-gutter: 4mm,
    ..for (name, roles) in devs {([#name -- #roles.join(", ")],)}
  ))
)
