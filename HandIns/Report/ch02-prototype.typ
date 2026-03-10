#import "config.typ": *

= Physical Prototype

//#note[Min 3, Max 5 pages]

//#note[The key goal of this part of the project is to develop a prototype of your game that distills out the core game play. The prototype should incorporate the game mechanics while providing only a crude approximation of other features like artwork.]

== Prototype Setup

The basis of the Prototype is a grid based level represented in a 2D side view.
Every player can do one action per turn, this constitutes moving one grid to the left or right and for Alexei using the grappling hook to swing around the ceiling (@fig:swing) and using the grappling hook to hook himself to Boris (@fig:radiation_zone) or Boris to himself (@fig:hook); Boris on the other hand has the additional possibility to move through the radiation zone, rotate his shovel and use his shovel to traverse waste water (@fig:waste_water).

The level has 5 different materials and objects: a starting and end door (magenta squares), waste water (green grass texture), normal floor and ceiling (brown texture), radiation zone (as indicated) and a one-way floor (indicated by a slim bar).

The starting door acts as an entry to the level, while the end door acts as the goal of the level. The waste water necessitates the use of the shovel to traverse it. The one-way floor only acts as a floor from above and can be moved through from below. The radiation zone acts like a barrier to Alexei, he cannot walk through it, on the other hand Boris is unaffected by it, possibly because of a thicker lead suite. The twist with the radiation zone is that Alexei can traverse it only, when he hooks himself to Boris on the other side of the radiation zone, because this reduces his exposure time to the radiation to an acceptable level.
Additionally Alexei cannot move over waste water to overcome this he again needs to rely on Boris to hook himself over.

Boris has a shovel attached to his figure, which he can rotate 360$degree$ and if the shovel points down, he can move over waste water.

Alexei has a grappling hook attached to his figure represented by a string and a block on the opposite side of Alexei. The block indicates where the hook is placed.



//#note[Include sketches and photos of your prototype in such a way that you can demonstrate how the prototype works and how the gameplay is modeled. How did you model environment, characters, and other features of the game?]

#align(center, image("figures/prototype/start.jpg", height: 9cm))

#grid(
  columns: 2,
  column-gutter: 5mm,
  row-gutter: 5mm,
  [#figure(
    image("figures/prototype/waste_water.png", height: 5cm),
    caption: [Moves over waste water by hooking himself to Boris]
  ) <fig:waste_water>],
  [#figure(
    image("figures/prototype/swing.png", height: 5cm),
    caption: [Alexei swings around anchor point on the ceiling]
  ) <fig:swing>],
  
  [#figure(
    image("figures/prototype/hook.png", height: 5cm),
    caption: [Boris hooks himself to Alexei]
  ) <fig:hook>],
  [#figure(
  image("figures/prototype/radiation_zone.png", height: 5cm),
  caption: [Alexei hooks himself to Boris to traverse the radiation zone]
) <fig:radiation_zone>]
)


== Playing Experience

//#note[Your experience playing the game. Was it fun?]

The overall playing experience was fun, all the while the moving of the character can get a little bit tedious for long straights of the level, especially in the second part of the level.

== Findings and Conclusion

//#note[Explain what you have learned from creating the prototype. What has proved to be harder (or easier) than expected? What design revisions have you made to your game based on your experience creating the prototype?]

One challenge was that our game heavily relies on realtime mechanics coming from the available movement 
and the dynamic reaction of the physics system to it.
This is in stark contrast to the static world our physical prototype of paper provides us. So we had to get creative to get our idea of the game to work in a static context with a round based move-set.
This restriction gave us the idea to include a radiation zone that only Boris can walk through, while Alexei can overcome the obstacle by hooking himself to Boris standing on the other side of the radiation zone.

Especially tricky was the translation of the swinging mechanic to the prototype. In the real game, the hook would have a dynamic length, but this would have required a lot more effort to build in the physical prototype. On the other hand, the use of the shovel to traverse waste water was easier than expected.

Another difficulty was the implementation of the launching mechanic, which we scrapped at the end for the physical prototype.