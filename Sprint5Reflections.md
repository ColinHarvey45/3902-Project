How the team performed: This sprint the team extended the finished first level in several directions, each of us taking our own topics from the sprint's list.
Sean added new powers for Link (holding the sword charges it, and letting go is a spin attack that sends out a sword wave), a half-second wait between arrows, faster and higher music on
the last heart, and a QUIT button on the menus that is clicked with the mouse. Colin added a challenge room behind a cracked wall in room 3, with tougher blue Goriyas guarding a magic
boomerang that crosses the whole room. Caden added the Konami cheat code. After playing the NES original side by side with ours, Frank fixed the differences he found (enemies appearing in
puffs of smoke, the map and compass on the HUD, six heart slots, starting with nothing, Stalfos and Gels behaving as in the NES, nothing sinking into blocks, a slower block push, hidden
carried keys, and items that have to be found before they can be used), then added a test project of about 1,460 automated tests and used it to refactor the whole game to the limits in
the instructor's code-quality slides (no class over 150 lines, no method over 25, fewer than 6 parameters, fewer than 3 levels of nesting) and the points from our code reviews and
refactoring sheet.

what worked was Splitting the sprint by topic, so everyone worked on their own part of the game and nobody's changes got in anyone else's way. Writing the tests before refactoring was
what made a refactor that size safe: they were written against the game as it was, so when every class over the limit was split up, the tests showed in seconds that nothing the player
sees had changed, and they caught the one place where test code still assumed the old enemy classes. Playing the real NES game next to ours gave a clear list of what to fix, as it did in
Sprint 4. The code reviews were useful again: the points from them (the inventory screen's name and the items it shows, the HUD keeping its position in a field, the sword-charging loop)
were all fixed this sprint.

Next plan is to show the finished game at the final demo, and to use what this sprint taught us on future team projects: start the work from the first day so it is spread over the
whole sprint, send every change through a pull request with a full rebuild and the tests run before merging, and write tests alongside new features instead of
at the end. 