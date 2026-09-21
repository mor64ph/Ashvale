# Ashvale — Story Bible

> The governing document for narrative, the way
> [00-ART-DIRECTION.md](00-ART-DIRECTION.md) is for creature design. Until this
> file existed the story lived in three places that could not see each other: a
> PRD outside the repo, ~4,900 words of dialogue scattered across
> `game/data/maps.json` and `game/src/World/StoryBeats.cs`, and the creature
> entries in `01`–`03`. This is where they are reconciled.

---

## 0. How to read this document

Ashvale's story is **mostly unwritten**. Act 1 is structurally finished and
narratively thin (§9 has the measurements), and Acts 2 and beyond exist only as
a list of nouns in the PRD. The hazard that follows from that is inventing canon
and then forgetting it was invented.

So every claim here carries a provenance tag, and they are not decorative:

| Tag | Meaning |
|---|---|
| **[SHIPPED]** | In the build. There is code or data behind it, cited. Changing it is a code change. |
| **[PRD]** | Stated in `Ashvale_Act1_PRD.md` (not in this repo). Authoritative intent, not yet implemented. |
| **[ART]** | Fixed by `design/00`–`03`, which is a finished and validated document set. |
| **[LOCKED]** | Decided by the author in conversation, superseding whatever the PRD said. |
| **[DRAFT]** | Written for this document to make Act 1 coherent. **Invented.** Overridable at zero cost — nothing else depends on it unless the tag says so. |
| **[OPEN]** | Genuinely undecided. Listed in §10. **Do not resolve one of these by writing it down confidently somewhere else.** |

If you are the author arriving with the full story: §10 is the list of holes
this document is shaped to receive, and §11 is what has to change in the build
when you fill them. Nothing tagged [DRAFT] should survive contact with your
version; nothing tagged [SHIPPED] can be contradicted without a code change, and
those are enumerated so you can price them.

---

## 1. The world

**Ashvale** is a basin, not a continent. **[PRD]** Everything in the game is
within about two days' walk, and the map graph in `game/data/worldmap.json`
reflects that: eleven named nodes, five of them settlements.

### The Cinderfall **[PRD]**

A reactor event roughly ten times Chernobyl, caused by an experiment on
**Corium** — a Wyldkin whose biology performs controlled fission and fusion.
The basin is ash, glass and slow poison. Corium vanished afterwards. Some
believe it died; some believe it is hiding.

Two things the shipped text establishes on top of that:

- The ash kills **slowly**. Ceris's family took nine years. **[SHIPPED:
  `StoryBeats.Ceris`]** This is the single most load-bearing detail in the
  setting's politics — every faction is an answer to *how long it takes*.
- Enough time has passed for a generation to have grown up after it. Kael is
  seventeen; the fall was longer ago than that. **[SHIPPED]** An exact number of
  years is **[OPEN]** (§10.1) and is deliberately never stated in the script.

### Wyldkin and Bonding **[SHIPPED / ART]**

Creatures are **Wyldkin**. Capture is **Bonding**, done with **Bond Orbs**;
the roster is tracked in a **Kinlog**. 100 species, all designed, all with art.

The design rule is `organism + wreckage + adaptation` **[ART]** — Wyldkin are
survivors of an industrial catastrophe, not animals wearing an element. Every
one answers: what did it survive, what did it incorporate, and what did that
cost it. Writing must respect this. A Wyldkin is never cute-by-default; it is
**alive despite something**.

Nine types: Ash, Ember, Verdant, Tide, Spark, Stone, Gale, Umbra, Memory.
**Memory is the strange one** — it is not an element, and the fact that it sits
in a table alongside Stone and Tide is a question the game has not yet asked.
**[OPEN]** (§10.2)

### Tribal Circles **[PRD / SHIPPED]**

Settlements organise into **Tribal Circles** rather than cities with gyms. Each
has a **Circle Elder** you battle for a **Sigil**. Act 1 ships two: the Circle of
Stone (Elder Tovak) and the Circle of the Weft (Elder Sable).

They are a genuine cultural system, not a badge rack. The two shipped Circles
are deliberate opposites and the game says so out loud: Stone endures
(`"WE ENDURED."` cut into the memorial), the Weft tends (`"The Weft chose the
harder thing — to tend, and mourn, and grow anyway."`). **[SHIPPED]** Every
further Circle should be a third answer to the same question, not a third
element.

### Cinderhearth, Cael Hollow, Voltspire, Tidereach **[SHIPPED, thin]**

Four more settlements exist, are walkable, have NPCs and shops and side quests,
and carry almost no story. Cinderhearth is an **Ashborn Legion town** the player
can simply walk into, which is a striking thing the script never remarks on.
Cael Hollow keeps an **Archive** and a **sealed Deepvault-era annexe** that
"nobody living set". These are the two with the most unclaimed narrative value
in the whole build. **[OPEN]** (§10.6)

---

## 2. Conventions

### Kael is silent **[LOCKED]**

The protagonist never speaks a line. Not one, ever, including internal
monologue presented as speech.

This was **not** true of the shipped build. The legacy script gave Kael ten
spoken lines and three barred-gate messages in his voice; all thirteen have been
rewritten (§3). The techniques the rewrite settled on, which later writing
should reuse:

1. **Second-person narration.** `"You look north, past her shoulder, at nothing
   she can see."` The established narrative voice is already second person, so
   this costs nothing.
2. **Parenthetical action.** `"(You shake your head. You never do.)"` Reserve
   these; they are strongest when rare.
3. **Hand the line to the other party.** Ceris now says Kael's rebuttal *for*
   him — `Ceris: Mm. "That's not mercy, that's giving up wearing mercy's face."
   Near enough?` — which keeps the writing and makes her sharper.
4. **Let silence be the content.** The Corium sighting turns Kael's cut line
   into `"It is beautiful. You have no word for why that should be allowed, and
   no way at all to ask."` Elari's existing reply, which begins "Because...",
   now answers a question he could not ask.

Two rules fall out of this. **Kael's silence must cost him something** — the
false accusation in Emberreach is now a scene where he cannot defend himself.
And **other characters must be allowed to misread it**, which is the entire
engine of the rival in §7.

### Register **[SHIPPED]**

Names are short, consonant-forward, faintly Anglo-Nordic, one word:
Maren, Ceris, Tovak, Sable, Kael, Vesna, Alder, Aurelia. Surnames are
rare enough to be significant — **Voss** is the only one that matters.

Dialogue is terse. People in Ashvale do not make speeches; they say the hard
thing and stop. Nobody explains the world to the player. The prose is plain,
present, and never whimsical about the disaster.

---

## 3. What was changed to make Kael silent

Recorded so that the change is auditable rather than folklore. All in
`game/src/World/StoryBeats.cs` except the last three.

| Beat | Cut line | Replaced with |
|---|---|---|
| Wake scene | `Kael: ...No. I never do.` | `(You shake your head. You never do.)` |
| Accusation | `Kael: I didn't touch your storehouse...` | `You don't answer. There has never once been an answer that worked.` — and the villager's reply was re-pointed at the silence |
| Elari glade | `Kael: You can talk. And I — I know you...` | `You have never heard it speak before. You are entirely certain you have heard it speak before.` |
| Elari glade | `Kael: ...Yeah. Whatever you are. Yeah.` | `You hold out a hand. It isn't steady, and you don't take it back.` |
| Ceris | `Kael: That's not mercy...` | `You don't answer. Your face does it for you.` + Ceris quotes him |
| Corium | `Kael: It's beautiful. Why is it so beautiful?...` | `It is beautiful. You have no word for why that should be allowed, and no way at all to ask.` |
| Act 1 close | `Kael: ...Dad.` | `You read the last two words again. Then the name. Then the name again.` |
| Act 1 close | `Kael: No. South...` | `You don't turn back. You don't decide not to, either — you simply find that you have not.` |
| Maren, first | `Kael: It feels like it's trying to tell me something...` | `You look north, past her shoulder, at nothing she can see.` |
| Maren, gift | `Kael: ...Thank you, Maren. For everything.` | `You don't have the words. Maren has never once needed you to have them.` |

Three `lockedMsg` strings on six warps (Emberreach south gate, Circle of Stone
south gate, Weft ridge gate) were Kael-voiced and are now narration. They live in
generated data, so the rewrite is a `MAP_FIXUPS` entry in `tools/port_data.js`
that asserts the old strings are still there before replacing them — if someone
re-authors those gates, the port fails rather than silently reverting Kael's
voice.

---

## 4. Factions and powers

### The Tribal Circles **[PRD / SHIPPED]**
Not a faction so much as the basin's surviving civic order. Fractured; uniting
them is the whole endgame **[PRD]**. Act 1 shows two that do not appear to
correspond much.

### The Ashborn Legion **[PRD / SHIPPED]**
They want to find Corium and detonate it, believing total annihilation is mercy
against slow suffering. Their leader is revealed later to be Kael's mother
**[PRD]**.

The shipped writing is careful with them and should stay that way: Ceris is
sympathetic, unarmed, sharing her lunch, and **correct about the facts**. Her
argument is only defeated by a value, never by evidence. Cinderhearth is a
functioning Legion town with a forge, a supply clerk and a barracks — people
live there. **[SHIPPED]** Nothing in Act 1 makes them an enemy. That is the
design and it should survive Act 2.

### The Hollow Archive **[SHIPPED, thin] / [DRAFT]**
Cael Hollow keeps the basin's records. **[SHIPPED]** What that makes them
politically is **[DRAFT]**: this bible treats them as neutral record-keepers
with no army and enormous latent leverage, because they are the only institution
that knows who was where when the fall happened. Vesna (§7) is their runner and
the first character to use that leverage.

### The Cinder Court **[PRD, undetailed]**
Named as the endgame antagonist. Nothing else is established. §10.4.

### The Still Three **[PRD, undetailed]**
Named alongside Elari and Chronarch as the time-travel apparatus. Nothing
else is established — not what they are, not whether they are Wyldkin, people
or places. §10.3.

---

## 5. The cast

### Kael **[PRD / SHIPPED / LOCKED]**
Seventeen. Orphan, taken in by Emberreach and blamed by it. Drawn since
childhood to a lake-forest where he has recurring memory-loss episodes. Silent.

What the shipped script establishes: the village blamed him for the first frost
the year they took him in; Maren raised him at the forge; the Hollow's intake
roll reads *"boy, unnamed, found"* with no parents and no line **[SHIPPED,
§7]**; his father was **Alder Voss**; his mother is unmentioned by anyone in
Act 1, which is correct — the PRD reserves her.

### Elari **[ART / SHIPPED]**
Memory/Gale. Story-granted, uncatchable, on screen for the whole game. A
moth-wisp. Speaks. Remembers things that have not happened. `"We've done this
before. We'll do it again."`

Two secrets are already planted and must not be disturbed **[ART]**:
- **Elari casts the wrong shadow** — six wings, not four, half a beat out of
  phase. **[NOT IMPLEMENTED — this document was wrong.]** It is described here,
  in `design/00` and `03`, and in Elari's sprite `notes`, which says it is "a
  separate shadow sprite in-engine, not in this albedo". There is no such
  sprite. Every actor in the game gets the same `TileArt.Shadow` — a squashed
  black ellipse with no species hook, no wing count and no phase — and nothing
  in `game/src` mentions Elari's shadow at all. Found while briefing an artist
  on it as though it shipped. The *other* secret below is genuinely in the
  build, which is exactly what made this one easy to believe.
- **Elari's hum and Corium's tone are the same note.** The `echoling` dex entry
  says an echoling "hums the exact note Elari hums", which makes the note
  reproducible, and Vesna's team now uses that.

### Maren **[SHIPPED]**
The blacksmith who raised him. The caretaker the PRD asked for. Grants
`leaveEmberreach`; the only warm figure in Emberreach. Knew Alder Voss, and kept
quiet about him for years. Three scenes, and they are the best-written material
in the build.

### Ceris **[SHIPPED]**
Ashborn Legion recruiter. One scene, plus a repeat line. Sympathetic,
unhurried, correct about the facts. Hints at the Legion's leader being a woman
whom the ash took something from. First contact, not confrontation. **[PRD]**

### Doran — **cut** **[LOCKED]**
He is not in the build any more, and this entry exists so the deletion is
auditable rather than a name that quietly stopped appearing.

Doran was a Warden of Kael's age who fought him in the yard at the Circle of
Stone and again at the Weft, and lost both times with good grace. He was a rival
in embryo, written before there was a rival: no origin, no motive beyond wanting
to be first, no starter of his own, and no scene that was not "gatekeeper before
the Elder".

Once Vesna existed he was redundant in the most literal way. His two locations
were a strict subset of her five, and the two towns he fought Kael in were the
two towns she fights him in. Two recurring young Wardens, same age bracket, same
road, same pair of Sigil towns, and only one of them had a reason to be there.

He was **merged into Vesna, not simply deleted** — §10.5 records the decision
and §7 records what she absorbed. The structural job he was doing is real and is
still done: somebody stands between the player and each Elder, and somebody says
out loud that a Circle does not hand a Sigil to a stranger.

### Vesna **[DRAFT — the rival, specified in §7]**

### Elder Tovak **[SHIPPED]**
Circle of Stone. Lost his sons, an eye, and the taste of clean water; still
here. Teaches exactly one lesson — *stand up* — and knows it is the only one he
has. Ace: Monolith.

### Elder Sable **[SHIPPED]**
Circle of the Weft. Tends, mourns, grows anyway. Reads people accurately and
gently; sees Kael's grief on sight. Ace: Verdania.

### Alder Voss **[SHIPPED, absent]**
Kael's father. Came into Emberreach off the ash with burns down one arm and a
head full of numbers. Said he had found something that could "unmake the
Cinderfall". Left one night and did not come back. Wrote the Act 1 closing
fragment: *"...CINDER-0 remains stable within the Deepvault. Containment holds.
It is not a weapon and it was never a weapon. Whoever finds this: it is a
CHILD."*

Two things are now established about him that were not before, both load-bearing
for the rival: he was **Containment lead, second shift** on the Corium project,
and he is **in the Hollow's ledger of the people responsible**. **[DRAFT]** —
but a cheap and reversible kind: his guilt is asserted by Vesna, who is not a
neutral narrator, and the fragment argues the other way. §10.7.

### Kael's mother **[PRD, reserved]**
Leader of the Ashborn Legion. Unmentioned in Act 1 by anyone, deliberately.
Ceris's `"the one who leads us... before the ash took what it took from her"` is
the only seed. §10.8.

---

## 6. Act 1 as implemented

The PRD's nine beats against what the build actually does. Levels are the
shipped team levels. "Gate" is the story flag that opens the next area.

| # | PRD beat | Implemented as | Gate |
|---|---|---|---|
| 1 | Cold open, prologue flashback | `prologue` map, no HUD, 22 lamps in a path; walk to the light; `prologueEnd` | `prologueDone` |
| 2 | Emberreach, hostility, caretaker, tutorial | `emberreachEnter` wake scene; 3 cold villagers; Maren at the forge | — |
| 3 | Lake-forest, meet Elari, capture tutorial | `elariGlade`; grants Elari Lv5, 3 Bond Orbs, 2 Salves; scripted Cindermouse Lv4 | `metElari` |
| 4 | Return, final straw, caretaker's gift, leave | `accusationDone` accusation scene; Maren names Alder Voss, gives 300 cinders and supplies | **`leaveEmberreach`** |
| 5 | Tribal Circle #1, rival introduced, Sigil #1 | Ashen Road → Circle of Stone. **Vesna meets him on the road**, then again at the memorial on arrival; **her first fight**; Tovak (Gravelkin 11 / Monolith 13) | **`sigil1`** |
| 6 | Ashborn first contact, not a battle | `ceris` on the Long Verge, trigger + NPC. **Vesna's reaction scene two rows south** | — |
| 7 | Tribal Circle #2, contrast, rival rematch, Sigil #2 | Circle of the Weft. **Vesna sighted at the channel on arrival, then her second fight**; Sable (Marshmaw 16 / Verdania 18) | **`sigil2`** |
| 8 | Corium sighting, no battle, mythic | `coriumSighting` on the Cinderfall Overlook; Kinlog logs `??? — data corrupted` | `coriumVisible` |
| 9 | Act 1 close, father breadcrumb, keep travelling | `Act1Close`: the Deepvault fragment, **Vesna's ledger scene**, credits | `act1done` |

Everything in **bold** in the last column is a real progression gate, proved
openable by `WorldCheck.CheckProgressionGates`.

### Optional content **[SHIPPED]**

Reachable only after `sigil1`, via the Long Verge's west road: Crossreed (hub,
inn, exchange), Cinderhearth (Legion town), Voltspire (salvage), Cael Hollow
(Archive, sealed vault), and after `sigil2` via the Weft: the Fenway, Reedhollow,
Tidereach. Ten trainers, thirteen quests, four shops, three healers. Plus the
post-Act-1 Warden's Trial gauntlet at the Weft.

This is roughly half the walkable world and it carries almost no story. It is
where Act 1's playtime is supposed to come from and where its writing isn't.

### The one structural oddity

The Act 1 **finale is not the hardest content in Act 1.** Sable's ace is Lv18;
the optional Salt Road trainers field Lv21, and the Warden's Trial goes to Lv46.
A player who explores west and south arrives at the mythic Corium sighting
overlevelled and unthreatened. Noted, not fixed. §10.9.

---

## 7. Vesna — the rival

**[DRAFT in full.]** Nothing about her is in the PRD beyond the line
"Rival Warden — recurring foil. Should NOT be a Legion member — keep factions
and rivalries separate." She is built to that constraint and to the silent
protagonist, and she is built so she can be replaced: she gates nothing, so
cutting her cannot make the game unfinishable.

### Concept

> A girl with a ledger of everyone the Cinderfall killed, who has decided that
> grief is a bookkeeping problem — and who keeps running into a boy who will not
> give her a single word to write down.

**Vesna**, nineteen. Runner for the Hollow Archive at Cael Hollow: the person
who goes out into the basin and copies down what is left. Stamped serial plates,
memorial names, intake rolls. *"People burn. Paper burns. Stamped steel
doesn't."*

She carries a book. It is not a Kinlog. It is a ledger of names — everyone who
worked the Corium project, everyone who was in the basin when it fell, everyone
who has died of the ash since. She has been adding to it since she was eleven.
It has two columns. **Guilty**, and **dead**.

### Why she is the way she is

Her father is alive in a back room in Cael Hollow, eight years into ash-lung,
measuring the day by how many times he has to stop talking. She does not go in
before noon, because he can hear her not knowing what to say.

This is the same fact that made Ceris. Ceris watched nine years of it and
concluded *end everything*. Vesna is watching eight years of it and has
concluded *find out who*. The rival and the Legion are two answers to one
arithmetic, and the script says so to the player's face on the Long Verge. The
rival is therefore not a third plot — she is the setting's central question with
a name on it.

### Why she keeps crossing Kael's path

Not ambition, and nothing as thin as wanting to be first. She is walking the
same road because it is her job, and she keeps arriving before him because she
is better organised and has a two-year head start. The Sigil circuit and the
Archive's survey route are the same route.

What makes it a rivalry rather than a coincidence is that **she cannot file
him.** A person with no parents, no line and no voice is a blank in a book that
is the only thing keeping her upright. She measures him the only way she knows
how — by fighting him — and the measurement keeps coming back wrong.

And the trail she is actually on ends where his does. She is looking for the
people responsible for the Cinderfall. His father is one of the names.

### Personality, against a silent protagonist

Precise. Dry. No small talk. She treats conversation as data collection and is
accurate about everything except people. Her humour is deadpan and she does not
know it is humour. She is not cruel; she is *unsoftened*.

The device the whole character runs on: **she narrates Kael to himself, and gets
him wrong.** Every encounter ends with her filing a one-line classification, out
loud, and amending the previous one. A silent protagonist normally leaves a hole
where his interiority should be; she fills it, badly, in public, and the player
gets to disagree with her. Her arc is measured by how wrong the entries are.

| Where | The entry |
|---|---|
| Ashen Road | *"Emberreach. Seventeen. Won't speak. Category: nothing yet."* |
| Circle of Stone, arriving | *"You're still down as 'nothing yet.' I left the line open instead of closing it, which is not a thing I do."* |
| Circle of Stone, after the fight | *"Amend. Not nothing. Stubborn — and not the loud kind."* |
| The Long Verge | *"Amend: he thinks he's picked a side. He hasn't. There are no sides. There's a list, and every last person is on it."* |
| Cael Hollow | She shuts the book. Nothing is written. |
| Circle of the Weft | *"Amend: he is better than I am. I've put that down in ink, because I know I won't want it there later."* |
| Cinderfall Overlook | *"Alder Voss. Containment lead, second shift. Page four hundred and six, column one."* |

The last one is correct, and it is about his father, not about him. That is the
turn: the first entry she gets right is the one that stops being about the
person in front of her.

The two Circle-of-Stone rows are one town and two entries, and they are the
merge in §10.5 showing through. She files a holding note when the player walks
in, and the fight makes her correct it inside the same hour. It is the only
place in the Act where the device fires twice, and it is the one place the
pacing needed a rung — it is exactly where Doran's warm-up fight used to sit.

### The starter, and why it plays against Elari

**Gloamkit** (Umbra) → **Umbrafang** at Lv17 → Duskwarden at Lv36.

Elari is **Memory/Gale**. Umbra hits Memory ×2 and Gale ×2 — **×4 into the
player's irreplaceable story companion**, and there is no other early-route
line that does this. The rival's starter is the one creature in Act 1 that can
delete Elari in a turn.

It is not one-sided: Elari's Gale moves are ×2 back into Umbra. The matchup is a
knife-fight in both directions, which is the correct shape for a rival — and it
teaches the player, early and without a tutorial, that leaning on Elari is a
losing habit.

Her second Wyldkin is an **echoling** (Memory). The dex entry reads *"A faint
after-image of a Wyldkin that may not exist yet. It hums the exact note Elari
hums."* **[ART]** She has a copy of the miraculous thing Kael has, she knows it
is a copy, and she says so after losing at the Weft. It also quietly puts a
second instance of the Elari/Corium note in the player's hands without
explaining anything.

| Fight | Team | Scaling | Reward |
|---|---|---|---|
| Circle of Stone | Dustcrow, **Gloamkit** | ace = `max(11, party avg + 1)` | 220 |
| Circle of the Weft | Echoling, Dustcrow, **Umbrafang** | ace = `max(18, party avg + 2)` | 460 |

Both scale to the party. She is always a level or two ahead — mechanically,
because the player may arrive having cleared the whole optional west;
narratively, because being a step ahead of Kael is the character.

These are still the only two fights she has. The merge (§10.5) deliberately did
**not** add a third and a fourth in the towns Doran fought in, because they are
the same two towns: two Wardens each fighting Kael twice in one place is the
redundancy, and four fights would have been the redundancy kept and rebranded.
What his scenes carried moved into hers as writing and as placement instead.

### Where she appears

Six scenes, two of them battles, and two of the six now open with an arrival
beat that announces her before the player can reach the Elder. Placement is
synthesised in `tools/port_data.js`; dialogue and teams are in
`game/src/World/StoryBeats.cs`.

1. **Ashen Road (`route1`)** — first meeting. Introduced by the map's `onEnter`,
   which is unmissable because this is the only road out of Emberreach. She is
   kneeling at a wrecked cart copying a serial plate. Files him as *nothing yet*.
2. **Circle of Stone (`circle_stone`)** — announced by the map's `onEnter`,
   which is the beat that used to introduce Doran: she is already at the
   Cinderfall memorial counting names, she says out loud that the Circle will
   not hand a stranger a Sigil, and she tells the player to come to her before
   Tovak. Talking to her at the memorial reveals she looked him up and found a
   blank. **First battle.**
3. **The Long Verge (`route2`)** — trigger pair plus NPC, two rows south of the
   Ceris scene, sitting in the exact spot Ceris sat in. The ideology scene. Has
   an alternate opening if the player reached the Verge from the west and has
   not met Ceris yet.
4. **Cael Hollow (`cael_hollow`)** — optional, off the west branch. At the
   Remembering Stone with the book shut. Her father. *"You're good at this. The
   nothing. I had it down as a defect."* The humanising scene, deliberately on
   the path only an explorer takes.
5. **Circle of the Weft (`circle_haven`)** — sighted from the gate on arrival,
   because she got there first again and Elari cannot work out how. Boots off at
   the clean-water channel, the least composed she is ever seen; she gives the
   player the Archive's read on Sable before the fight, which is Doran's old
   scouting line rebuilt out of evidence instead of simile. **Second battle.**
6. **Cinderfall Overlook** — inside `Act1Close`, between the research fragment
   and the credits, so it cannot be missed. She reads *A. Voss* over his
   shoulder, finds the page without looking, and the rivalry changes shape.
   Ends on *"Find the Deepvault before I do. I mean that as a warning and I mean
   it as a favour, and I could not tell you which is on top."*

### Her Act 1 arc, in one line each

Files him as nothing → measures him and is wrong → recognises her own argument
in the Legion's mouth → lets him see the cost of hers → concedes he is better →
discovers he is the son of a name in column one.

### Room to grow

She ends Act 1 holding a fact Kael has just learned and cannot answer, with a
destination (the Deepvault) and no decision about him. Nothing forecloses:
antagonist, reluctant ally, or the person who turns out to be right. The
constraints Act 2 inherits are only these — her ledger has no column for the
innocent child of a guilty man, and her father is still alive, which means she
still has something to lose. Everything past that is §10.10.

### Data mechanism

Her NPC records, her visibility gates, `route1`'s `onEnter` and the Verge
triggers are **synthesised in `tools/port_data.js`**, alongside the derived
species fields the porter already adds. `game/data/*.json` is regenerated from
frozen `legacy-web/` sources, so this is what survives `node tools/port_data.js`.

The two Circle arrival beats are the exception: `circleStoneEnter` and
`havenEnter` are legacy `onEnter` hooks that already existed, so she rides them
rather than adding anything to the map data. Deleting Doran did need the porter,
because his two NPCs come out of frozen `legacy-web/js/data/maps.js` — that is a
`MAP_FIXUPS` entry which asserts both are still present and still talking to the
beats they used to talk to, so a re-authored Circle fails the port instead of
quietly putting him back.

Everything she says and every team she fields is in `StoryBeats.cs`, because
that is where all the other Act 1 script already lives. The split the data
already draws is: **maps say where, beats say what.**

The alternative — a new JSON file wired into `GameData.Load()` — was rejected
because it would need a merge path in `WorldScene` and would be invisible to
`GameData.Validate`, `WorldCheck.Run` and `CheckProgressionGates` unless that
logic were duplicated. That is precisely the failure mode this project keeps
hitting (HANDOFF §5, "assets and data that exist and are never used"). Going
through the porter means the rival is checked by everything that already checks
everyone else, with no new code path.

The placement helper asserts every cell is walkable, unoccupied, and **not the
only approach to a warp** — because `WorldCheck.Reachable()` flood-fills tiles
and not actors, so an NPC parked in a doorway would seal a map with every check
passing. That is the Maren's Forge bug with a person instead of a wall. The
guard is mutation-tested: moving her to `cael_hollow (4,4)` fails the port with
*"is the only approach to the warp to 'cael_archive'"*.

---

## 8. Act 2 and beyond — what the PRD names

Everything here is a **noun the PRD uses and does not define.** It is recorded
so that nobody re-derives it from scratch, and so that the gaps are visible as
gaps rather than as things somebody forgot to look up.

### The endgame sentence **[PRD, verbatim]**

> Defeat the Cinder Court, become **The Unifier**, use that legitimacy to unite
> the Tribal Circles against extinction, and use Elari + The Still Three +
> Chronarch to time-travel and prevent the Cinderfall.

That sentence is the entire specification. Each clause below is what can and
cannot be said about it today.

**Fusion Evolution** — an Act 2+ mechanic, explicitly out of scope for Act 1
because it would overload the tutorial. **[PRD]** No rules, no cost, no
restriction, no fiction. Nothing in the 100-species roster is built for it: no
species has a fusion partner field and `Species` has nowhere to put one. Note
that the roster already contains an evolution *system*, and "fusion" and
"evolution" being one word in the PRD is itself ambiguous. §10.11.

**The Still Three** — named once, as part of the time-travel apparatus.
Nothing else. Not established whether they are Wyldkin, people, places or
states. If they are Wyldkin they are not in the roster, and the roster is
closed at 100 with all art authored. §10.3.

**Chronarch** — named once, in the same list. The name implies a ruler of
time. Not established whether it is a Wyldkin, a person, a title, or a machine.
Not in the roster. §10.3.

**Time travel** — the endgame verb. The mechanism is Elari plus the Still Three
plus Chronarch. Whether it is a single terminal act or a usable mechanic is
undefined; whether preventing the Cinderfall unmakes the entire game's world —
and every character in it, including Vesna's father and Corium — is the obvious
thematic question and is not addressed anywhere. §10.12.

**The mother reveal** — the Ashborn Legion's leader is Kael's mother. **[PRD]**
Act 1 is correct to withhold it; the only seed planted is Ceris's remark. Not
established: whether she knows Kael is alive, what the ash took from her, or
whether she and Alder Voss were both on the Corium project. That last one would
make the Voss family the cause of the Cinderfall on both sides, which is either
the best idea in the story or one coincidence too many. §10.8.

**The Cinder Court** — the endgame antagonist, named once. Not established
whether it is the Legion's leadership, a Circle institution, something to do
with Corium, or none of these. Nothing in Act 1 refers to it. §10.4.

**Becoming The Unifier** — the title earned by defeating the Cinder Court, used
as political legitimacy to unite the Circles. **[PRD]** Implies the Sigil system
scales into something the Circles collectively recognise. Act 1 ships two Sigils
of an unstated total. §10.13.

**Corium** — the most defined of these, because the art bible specified it in
full. **[ART]** 128×128, BST 800, uncatchable, seen once from an overlook, never
fought in Act 1. It is *the catastrophe*, not a survivor of it. Alder Voss calls
it **CINDER-0**, says it is contained in the **Deepvault**, and insists *"it is
a CHILD."* The Legion wants to detonate it; per Elari, "others want to wake it",
and who those others are is undefined. §10.14.

---

## 9. The measured state of the script

Counted, not estimated: every dialogue string in `game/data/maps.json`
(NPC talk, one-shot text, sign text, shop and healer lines, locked-gate
messages), every quest title, description and step in `game/data/quests.json`,
and every prose string literal in `StoryBeats.cs`.

| | Before the rival | After the rival | After the Doran merge |
|---|---|---|---|
| Story beats (`StoryBeats.cs`) | 2,103 | 3,771 | 3,870 |
| Map dialogue (`maps.json`) | 2,358 | 2,434 | 2,434 |
| Quests (`quests.json`) | 417 | 417 | 417 |
| **Total written words** | **4,878** | **6,622** | **6,721** |

The PRD targets **8–12 hours** for Act 1.

Say it plainly: **Act 1 is structurally complete and narratively thin.** Every
beat the PRD asks for exists, is reachable, and is gated correctly. But 4,878
words is about twenty minutes of reading. A 32-map, 128-NPC, 13-quest,
10-trainer world is carrying roughly a novella chapter of text, and half the
walkable map — Crossreed, Cinderhearth, Voltspire, Cael Hollow, Reedhollow,
Tidereach and the six routes between them — has almost none of it. The gap
between 4,878 words and 8–12 hours is not a content gap, it is an order of
magnitude.

Adding the rival moved it to 6,622 (+36%), which changes the number and not the
verdict.

Folding Doran into Vesna (§10.5) is a further net **+99 words**, all of them in
`StoryBeats.cs`, for a total of **6,721**. Two scenes came out and what replaced
them is longer than what it replaced, which is the expected shape of a merge
that keeps the work the cut scenes were doing rather than just deleting them.
`maps.json` does not move at all: Doran's two NPCs carried a name and a talk
hook and not one word of dialogue of their own.

For scale: the two Elders have three scenes between them. Maren, who raised the
protagonist, has three. Cinderhearth — a town belonging to the faction that
wants to end the world — has five NPCs and no story at all.

---

## 10. Open questions

Not a wishlist. These are the specific places where this document declines to
invent, and where the author's version of the story should land.

A resolved question keeps its number and says how it was resolved rather than
disappearing, because these numbers are cited from §11 and from comments in the
code. Thirteen of the fourteen are still open.

1. **How long ago was the Cinderfall?** Never stated. Kael is 17 and postdates
   it; Vesna's father has been dying for eight years; Ceris's family took nine.
   A number would constrain all three.
2. **What is the Memory type?** It sits in a table with Stone and Tide as though
   it were an element. Elari, Corium's note, the echoling and the whole
   time-travel apparatus hang off it. Nothing says what it *is*.
3. ~~**The Still Three and Chronarch: what are they?**~~ **Resolved: Wyldkin.**
   The author's full story draft (2026-09-20) makes them creatures — three
   guardians and a fourth that holds time's direction — and a fifth mythical
   was added alongside them. **Designed, not yet in the roster.** See §12.
4. **What is the Cinder Court?** Nothing is established. Act 1 could plant it
   cheaply — there are unused institutions sitting in Cael Hollow and
   Cinderhearth — but only once it means something.
5. ~~**Doran and Vesna.**~~ **Resolved: Doran is cut and merged into Vesna.**
   **[LOCKED]** His two locations were a strict subset of her five, and the two
   towns he fought Kael in were the two towns she fights him in; he had no
   origin, no motive, no starter, and no scene that was not "gatekeeper before
   the Elder", and she has all of those. Merged rather than deleted, because he
   was doing two jobs worth keeping: the pacing beat that puts somebody in front
   of the player before each Elder, and saying out loud that a Circle does not
   hand a Sigil to a stranger. Both now belong to her — the first as arrival
   beats on `circleStoneEnter` and `havenEnter`, the second in her own voice at
   the memorial. He gained her no new battles; see §7. What his removal cost:
   nothing gated. `metDoran`, `beatDoran1` and `beatDoran2` opened no warp and
   no quest, so no flag changed hands.
6. **Cinderhearth and Cael Hollow.** A Legion town you can walk into freely, and
   a sealed Deepvault-era vault "nobody living set", both with no story. The
   vault in particular is one warp away from the Act 2 hook and is currently a
   sign.
7. **Was Alder Voss guilty?** The fragment argues he was the one person who
   understood Corium was alive. Vesna's ledger has him in the column for people
   who did it. Both are now in the build, and they disagree on purpose. Which is
   true is unresolved and should stay unresolved until the author decides.
8. **Kael's mother.** Does she know he is alive? What did the ash take from her?
   Was she on the Corium project too?
9. **Act 1's difficulty curve inverts.** The mythic finale is the weakest
   content in the act (§6). Fixable by gating, by scaling, or by deciding it does
   not matter.
10. **Where does Vesna go in Act 2?** Antagonist, ally, or the one who is right.
    Nothing in Act 1 forecloses any of them, deliberately.
11. **Fusion Evolution.** No rules exist. It also collides terminologically with
    the evolution system already shipped.
12. **Does preventing the Cinderfall unmake everyone?** Vesna's father, the Weft's
    gardens, Elari, Corium. The endgame's stated goal erases its own cast, and
    nothing in the PRD notices.
13. **How many Sigils are there in total?** Act 1 ships two of an unstated set.
14. **Who are the "others" who want to wake Corium?** Elari names them in the
    sighting scene and the game never returns to it.

---

## 11. What has to change when the real story arrives

So that the cost of overriding this document is known in advance rather than
discovered.

- **Anything tagged [DRAFT] is free.** Vesna included: she gates nothing, so
  deleting her cannot make the game unfinishable. The removal is her block in
  `StoryBeats.cs`, her entries in `GrantableFlags` and `KnownBeats`, and
  `addRival()` in `tools/port_data.js`. Since the merge it is slightly more than
  that: `circleStoneEnter` is hers outright and `havenEnter` has a paragraph of
  her in it, and both are Act 1 arrival beats that have to keep working without
  her. Doran is not a fallback — he is gone, and the `MAP_FIXUPS` entry that
  removes him would have to come out too.
- **Anything tagged [SHIPPED] costs a code change**, and there are only two
  files: `game/src/World/StoryBeats.cs` for scripted beats, and
  `tools/port_data.js` for anything that has to end up in `game/data/*.json`.
  **Never hand-edit `game/data/*.json`** — every file in the porter's
  `PORT_MANIFEST` is overwritten on the next port.
- **Anything tagged [ART] is expensive.** `design/00`–`03` is a validated set
  with 100 authored sprites behind it. Changing a creature's role is cheap;
  adding one is not.
- **New progression gates must be declared.** A flag-gated warp whose flag
  nothing can set fails `WorldCheck.CheckProgressionGates`. Add the flag to
  `StoryBeats.GrantableFlags`.
- **New beat names must be declared** in `StoryBeats.KnownBeats`, for `onEnter`
  and `trigger.run` as well as NPC talk actions — all three are now validated at
  load.
- **Re-measure §9 after any content pass.** The number in that table is the only
  honest answer to "how far along is the story", and it should never be
  estimated.

---

## 12. The five endgame creatures **[DESIGNED / NOT IN ROSTER]**

Resolves §10.3 and §10.11's first half. The author's full story draft makes the
Still Three and Chronarch **creatures**, and a fifth mythical was added beside
them: the thing that casts Elari's six-winged shadow.

Each was designed five ways and one chosen. The chosen designs live in
`tools/sprite/drafts/*.py` and render via `python -m tools.sprite.hires <family>`
at 768px with a matching black fill.

| Role | Type | Design | Working name |
|---|---|---|---|
| The one that **remembers** | Memory/Stone | `stillkeeper.keeper_bowed` | **Namestone** |
| The one that **grieves** | Memory/Tide | `stillmourner.veilhart` | **Mournmere** |
| The one that **endures** | Memory/Ember | `stillwarden.coalbearer` | **Longember** |
| Holds time's direction | Memory | `chronarch.driftback` | **Weatherkin** |
| Casts Elari's shadow | Memory/Umbra | `laterwing.looks_back` | **Aftwing** |

**They are deliberately NOT in the shipped roster.** The roster is asserted at
exactly 100 in `tools/sprite/build.py`, and the Kinlog denominator, the dex
numbering and the sprite-budget report all read off it. Promoting these five to
105 is an Act 2 task, not an Act 1 one — and five creatures a player cannot
reach would be this project's signature defect committed on purpose.

### What locking these five taught, which applies to any future creature

- **The trio shares a skeleton.** All three are standing beasts — four limbs,
  raised neck, distinct head, trailing element, 1.2–1.5× as tall as wide. The
  variation is crest, bearing, trailing element and material. A first attempt
  gave all three unrelated topologies and none of them read as a set.
- **Stay in the roster's own vocabulary.** Every shipped creature carries a
  `legacyShape`, and all fifteen values are animals. A first attempt optimised
  for silhouette novelty and produced rings, cairns, kilns and a bench — none of
  which is in the language the other hundred speak.
- **Judge large.** Four of five designers ranked their own work off 4x
  thumbnails and every ranking was wrong at 768px. `tools/sprite/hires.py`
  exists for this.
- **Memory-primary forces a pink body.** `palette.build` takes `base` from
  `types[0]`'s core alone and material only scales saturation about each pixel's
  own luma, so a light core cannot be darkened. All five are Memory-primary, so
  all five render mauve. Fix by flipping the duals to `Stone/Memory`,
  `Tide/Memory`, `Ember/Memory`, `Umbra/Memory` — which is arguably more correct,
  since Memory is what they *are*, not what they are made of. Check the Ember
  one specifically: Memory's accent is near-white, so its embers would render
  white.

### Midjourney prompts

Written and held outside the repo. If the five are ever drawn by hand or by an
image model rather than composed from geometry, the anatomy, materials and
one-visible-cost for each are recorded in the chosen draft's docstring.
