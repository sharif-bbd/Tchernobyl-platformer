#import "config.typ": *
#import "@preview/cetz:0.4.2"

= Formal Game Proposal

// #note[Max. 10 pages.]

// #note[A formal game proposal makes up the first chapter of your project notebook. The game proposal describes your game idea, provides a detailed development schedule, and gives a qualitative assessment of your project. The proposal should be professionally prepared, expressive, grammatically sound, illustrative of your efforts and process, and easy to understand. A good design effort can easily be hampered by a poor communication of what was done.]

== Game Description

// #note[Please fill out the following fact sheet. Provide a concise overview here and elaborate in more detail in the subsequent subsections.]

#table(
  columns: (auto, 1fr),
  [*Name*], [Chernobyl: Meltdown Protocol],
  [*Tagline*], [Throw precisely. Swing fast. Escape together.],
  [*Genre*], [Platformer, Puzzle, 2D, Co-op],
  [*Perspective*], [2D side view],
  [*Nr. of players*], [2],
  [*Input method*], [Controller],
)

=== Overview
// #note[What is the genre of your game? Is it a 2D or 3D game? Is it a single player or multiplayer game? Explain the main goal of the game and/or the main purpose to be achieved by players.]

// #important[You need to design a project whose complexity fits the timeline of the course and the skills of your group.]

// #important[Your game needs to really stand out in one way, but not all ways. Doing one aspect of it well will lead to a better game than doing a mediocre job on a lot of things.]

The game is a two-player co-op 2D platformer where players must work together to overcome obstacles and solve puzzles in order to progress. One player swings a shovel, while the other has a grappling hook, making cooperation essential to progress.

The game plays right after the nuclear disaster of Chernobyl.
The two players take on the role of the liquidators (Alexei & Boris) tasked with clearing of the Chernobyl disaster site.
Both players start in a room in the Chernobyl power plant and need to work together to reach the roof to escape.

The players also encounter optional items that help with saving Chernobyl (for example, Uranium fragments you have to neutralize). 

#pagebreak()
=== Background Story
// #note[Describe any background or storyline associated with the game.]


The game plays in the aftermath of Chernobyl. Chernobyl is in an unstable, dangerous state that endangers large parts of Eurasia. To mitigate these risks liquidators are needed to bring the situation under control.

The liquidators have to do numerous tasks to achieve that: 
- Draining the water from the basement to mitigate a vaporization explosion in the case that the hot nuclear fuel reaches the basement.
- Clearing graphite debris from the roof to reduce radiation levels.
- Building a tunnel to secure the ground water from the molten fuel.
- Extinguishing fires caused by the explosion.
All these tasks were done by the soviets in real life, we plan to implement some of these tasks and/or adding our own ideas of tasks that the liquidators have to fulfill on their escape route.


=== Design decisions

// #note[Here describe the core mechanics of your game, game play features, and visual style. What makes the game interesting and fun? While writing your design choices, don't forget to explain the reasons behind and how they follow the theme. Put mocked-up screenshots and/or sketches. Pencil sketches are fine. You don't need beautiful artwork at this point. You can also discuss how the controls are set up and whether it should support an XBox controller as an input method.]

The main mechanic plays around the idea that both players have different abilities/items and the levels are designed in such a way that both abilities are needed to proceed in the game, therefore cooperation is asked from the players.
Alexei has a grappling hook and Boris has a shovel.

Abilities of Alexei include (not definitive):
- Swinging around the anchor point of the grappling hook.
- Activating switches from afar.
- Pulling objects to themselves.
- Pulling Boris to themselves resp. pulling themselves to Boris if Boris is anchored to the ground with the shovel.

Abilities of Boris include (not definitive):
- Hitting the other player with the shovel causes them to be launched across the level, allowing them to reach higher areas that would otherwise be inaccessible.
- Standing on the shovel to clear ponds of nuclear water.
- Ramming shovel into the ground to anchor himself to the ground.
- Using shovel as pickaxe to climb on certain walls.
- Traversing zones of high radioactivity (due to better suit)

We chose these mechanics as they seem to allow for a lot of different interesting interactions.

#pagebreak()
Visual depiction of some of these abilities:
#columns(2, gutter: 5pt)[
  #image("./figures/abilities/ability_1.jpg")
  #image("./figures/abilities/ability_4.jpg")
  #colbreak()
  #image("./figures/abilities/ability_2.jpg")
]
#columns(2, gutter: 5pt)[
  #image("./figures/abilities/ability_3.jpg")
  #colbreak()
  #image("./figures/abilities/ability_5.jpg")
]

#pagebreak()
Art-Style: Pixel art + 3D models rendered at low resolution. Either pre-rendered graphics or rendered at runtime. We thought it looks cool. Chernobyl was also in 3D.

#figure(image("figures/toy_story_screenshot.gif", width: 50%), caption: [Toy Story (1995)])

Both players wear lead suits to protect themselves from nuclear radiation, but the suits reduce their jumping ability, forcing them to rely on their other skills and abilities to navigate the environment. Alexei has better mobility because he wears a less protective suit.

We plan to focus primarily on supporting XBox controllers with a possible extension to keyboard and mouse.

=== Reference games
// #note[Which games inspired you to create your game? Are there games that have similar game mechanics, visual style, etc.? What do you want to do differently in your game?]

- Celeste - A 2D platformer that relies on special abilities of the characters to reach the end.
- Portal 2 (Co-op Story) - A two-player platformer/puzzle game that requires close cooperation between both players to solve challenges and to progress through the levels.
- Fireboy & Watergirl - A 2D cooperative puzzle-platformer where two characters use their unique abilities to solve levels together.
- Toy Story (1995) - A hit game back in the day. Inspiration for the art-style.

While we took inspiration from all four games for game design, Portal 2 and Fireboy & Watergirl are both cooperative puzzle games, we focus on a different setting and new unique abilities for our protagonists.



== "Big Idea" Bullseye

// #note[Highlight the primary, central, most important conceptual idea of your game, as well as the central, supporting, extra-special, and impressive technical component. Your entire team should agree upon and buy into these two concepts during the design phase so that everything that goes into the project is focused and aligned around a common and unified goal. It sounds a bit obvious, but it's a powerful tool.]

// #note[Define the core idea and the technical innovation in the graphic big idea bullseye. The primary and secondary drives should be short, direct, and to the point.]

#align(center, cetz.canvas({
import cetz.draw: *
let blue = oklch(60%, 0.14, 260deg)
let red = oklch(60%, 0.2, 25deg)
set-style(stroke: none)
circle((0, 0), radius: 2.5, fill: blue)
circle((0, 0), radius: 1.5, fill: red)
set-style(mark: (start: (symbol: ">")))
set-style(stroke: 7mm + red.lighten(15%))
line((0, 1), (8, 1))
set-style(mark: (start: (symbol: ">")))
set-style(stroke: 7mm + blue.lighten(15%))
line((1.5, -1), (8, -1))
content((0, 0), text(fill: white, [Big Idea \ Bullseye]))
content((1.5, 1), anchor: "west", text(fill: white, [Co-op puzzle platformer]))
content((3, -1), anchor: "west", text(fill: white, [Grappling hook mechanics]))
}))


== Technical Achievement

// #note[Your game should include at least one core technical item. This technical element should help your game stand out in an innovative way by providing an element that goes beyond the normal functionalities. This is your chance to select a concept from another course or something that you have always been interested in and implement it in the context of your game. Try to impress us, while still ensuring that the concepts you target fit within the scope of the course.]

// #note[This section should detail the core technical item you plan to include. You are free to present more than one idea, but remember that it's better to be super successful at one item than to try to include many and fail.]

The main technical achievement is the grappling hook mechanics, allowing greater vertical mobility to the players but also different abilities meant to complete the different tasks available. The main aspects of the grappling hook mechanics are: 

- Wrapping around a corner and using the rope to swing following the path of a pendulum, potentially jumping off to bridge gaps
- Allowing the player to hoist himself to the base of the grappling hook to reach higher surfaces
- Attaching to objects so that the player can move/pull them towards him
- Attach to specific anchor points and let rope fall down to allow second character to climb up it

As a secondary technical achievement, we implement the ability to replay the inputs performed during a level, allowing the players to save their fastest clear of a level. Speedrun-friendliness is one of the game's main elements of focus. This includes:

- Deterministic physics (e.g. using fixed point arithmetic)
- Having a timer in-game, both per-level and for the entire playthrough
- Replaying performed inputs
- Ghost overlays for the fastest clear of a level for easy comparison
- Game mechanics that make for a satisfying experience for casual players and speedrunners

#pagebreak()
== Development Schedule

// #note[The development schedule is crucial and should contain two basic parts. First, you must provide a layered development description of your game that divides the development schedule into five categories based on how crucial each element is. Second, you must provide a timeline for the course including major milestones and deliverables.]

// #note[Structure your development so that you complete each layer before going on to the next. Plan exactly what is entailed in each layer, and which team member is going to do each component. Include this layered description in your proposal.]

=== Layered Task Breakdown

// #note[You can't accurately anticipate how long each step in your project is going to take. Consequently, you need to make a detailed development schedule that is layered.]

==== Functional Minimum

- Controller input
- Player physics implementation
- Base implementation of the following player mechanics:
 - Shovel launching
 - Grappling hook attaching to the wall
- Collision with tile-based level
- Simple testing level

// #note[Minimal items to make something that you might call a game. You'd be embarrassed if you only got this far, but at least it'd be something.]

==== Low Target

- Full implementation of the player mechanics
- Graphics for the players
- Levels that are fun to play and connect well with the theme/setting of the game

// #note[Your target for what you want to get done -- the least possible to feel sort-of OK about the result.]

==== Desired Target

- Sound effects
- Graphics for one level
- Nail the implementation of the gameplay mechanics
- Speedrun-friendliness:
 -  Levels that support multiple difficulty levels -- for example, by including optional shortcuts that are only achievable when players have perfected their cooperation and fully mastered the mechanics and abilities.
 - Speedrun timer

// #note[This is what you're aiming for, if things go reasonably well.]

==== High Target

- Multiple tilesets for levels
- Ghost replays
- Soundtrack

// #note[It might be possible to get this much done, if all goes extremely well.]

==== Extras

- Online multiplayer over the internet
- User generated levels and content
- Online Leaderboard

// #note[Stuff that you know you can't get done this semester, but you might add later if you decide your game is cool enough to keep working on after the class is over, just for fun.]

#pagebreak()
=== Task List

// #note[Fill out the table listing the tasks necessary to develop your game. Who is responsible for each task, how many hours do you estimate will each task require, etc. The table is split into 3 sections, corresponding to the Functional Minimum, Low Target, and Desired Target respectively.]

// Only edit this
#let tasks = (
  // Functional minimum
  (
    // Who, What, Hours, Weeks (from, to)
    ("All", "Brainstorm design", 4, (1, 2)),
    ("All", "Barebones MonoGame application", 2, (3, 3)),
    ("All", "Physics Design Choices", 2, (3, 3)),
    ("Peer", "Physics / Player movement / Collision", 6, (3, 4)),
    ("Sharif", "Level Representation / Level design", 8, (3, 4)),
    ("Joël", "Controller input", 5, (3, 5)),
    ("Liam", "Base hook Mechanics (attaching to walls)", 8, (3, 5)),
    ("Finn", "Base shovel Mechanics (launching the other player)", 8, (3, 5)),
    ("Yanik", "Test level creation", 5, (3, 5)),
  ),
  // Low target
  (
    // Who, What, Hours, Weeks (from, to)
    //("Finn", "Technical Graphic Stack", 10, (4,6)),
    ("Yanik", "Player graphics", 10, (6, 7)),
    ("Liam", "Simple level editor", 10, (6, 8)),
    ("Finn", "Full shovel physics", 10, (6, 8)),
    ("Peer", "Full hook physics", 15, (8, 10)),
    ("Joël", "Interacting with the level (e.g. switches)", 10, (6, 10)),
    ("All", "Basic Level Layout / Puzzles", 20, (6, 10)),
  ),
  // Desired target
  (
    // Who, What, Hours, Weeks (from, to)
    ("All", "Speedrun timer", 2, (9, 9)),
    ("All", "Refining abilities", 7, (9, 12)),
    ("All", "Level Graphics / Theme", 20, (9, 12)),
    ("All", "Implementing sound effects", 5, (9, 12)),
    ("All", "Create tutorial levels", 10, (9, 10)),
    ("All", "Create interesting levels", 20, (9, 12)),
    ("All", "Gameplay serialization", 8, (10, 12)),
  )
)

#table(
  columns: (auto, auto, 1fr, auto),
  // inset: 6pt,
  // rows: 1fr,
  align: (center, center, left, center),
  [*Task*], [*Who*], [*Description*], [*Hours*],
  ..for (i, (who, what, hours, _)) in tasks.join().enumerate() {
      ([#(i + 1)], [#who], [#what], [#hours])
  },
  table.hline(y: 1 + tasks.at(0).len(), stroke: (thickness: 3pt)),
  table.hline(y: 1 + tasks.at(0).len() + tasks.at(1).len(), stroke: (thickness: 3pt))
)

// Estimated effort (calculated automatically):

// #let sum_effort(name) = tasks.join().fold(0, (acc, x) => {
//   if x.at(0) == name {
//     return acc + x.at(2)
//   } else {
//     return acc
//   }
// })

// #table(
//   columns: (1fr,) * 6,
//   [Liam], [Sharif], [Finn], [Peer], [Joël], [Yanik],
//   [#sum_effort("Liam") hrs],
//   [#sum_effort("Sharif") hrs],
//   [#sum_effort("Finn") hrs],
//   [#sum_effort("Peer") hrs],
//   [#sum_effort("Joël") hrs],
//   [#sum_effort("Yanik") hrs]
// )

#pagebreak()

=== Timeline

// #note[Fill out the Gantt chart, showing when each task will be started and finished, etc. The double vertical lines refer to hand-ins (game proposal, physical prototype, interim demo, playtesting & alpha release, jury release, and the final release after week 15), please refer to the course webpage for more information. The table is split into 3 sections, corresponding to the Functional Minimum, Low Target, and Desired Target respectively.]


#let n_weeks = 15

#table(
  columns: (auto, auto, ..(1fr,) * n_weeks),
  align: center,
  stroke: (x, y) => {
    if x < 2 or y < 1 { return 1pt + luma(40%) }
  },
  table.cell(stroke: none, colspan: 2)[],
  table.cell(colspan: n_weeks)[Week],
  [*Task*], [*Who*], ..for i in range(n_weeks) {
    ([*#(i + 1)*], )
  },
  ..for (i, (who, _, _, (from, to))) in tasks.join().enumerate() {
      (
        table.cell(y: i + 2, x: 0)[#(i + 1)],
        table.cell(y: i + 2, x: 1)[#who],
        table.cell(y: i + 2, x: 2 + from - 1, colspan: to - from + 1, box(fill: oklch(60%, 0.14, 150deg), width: 100%, height: 3mm, outset: 0.5mm))
      )
  },
  table.hline(y: 2),
  table.hline(y: 2 + tasks.at(0).len(), stroke: (thickness: 2pt)),
  table.hline(y: 2 + tasks.at(0).len() + tasks.at(1).len(), stroke: (thickness: 2pt)),
  table.hline(y: 2 + tasks.at(0).len() + tasks.at(1).len() + tasks.at(2).len()),
  table.vline(start: 1, x: 4, stroke: (thickness: 1pt, dash: "dashed")),
  table.vline(start: 1, x: 5, stroke: (thickness: 1pt, dash: "dashed")),
  table.vline(start: 1, x: 7, stroke: (thickness: 1pt, dash: "dashed")),
  table.vline(start: 1, x: 10, stroke: (thickness: 1pt, dash: "dashed")),
  table.vline(start: 1, x: 12, stroke: (thickness: 1pt, dash: "dashed")),
  table.vline(start: 1, x: 14, stroke: (thickness: 1pt, dash: "dashed")),
  table.vline(start: 1, x: 17, stroke: (thickness: 1pt, dash: "dashed")),
)

#pagebreak()
== Assessment

// #note[Tell us what the main strength of the game will be. What part is going to be the coolest? Who might want to play this game? What do they do in the game? What virtual world should the system simulate? Basically, you are setting up a world view for your subsequent design. What criteria should be used to judge if your design is a success or not?]

The game will subsequently introduce the abilities and mechanics used to solve the puzzles without relying on lengthy texts but through a learning by doing approach with "tutorial" levels. The players should then be able to combine the learned mechanics and solve growingly more complex puzzles. The game should appeal to both the casual player that wants to play a chill game with a friend, and passionate players trying to achieve the fastest run possible.
