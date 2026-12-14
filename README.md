DGD721\_Final\_Project\_Omer\_Efe\_Harbili



CODE CLEANER

You play a developer living inside a code editor. Walk around the file, hold the left mouse button to vacuum up red error blocks and grap coffee to keep your energy up.

Every error you suck up cost energy. If you energy hits zero you burn out and can't move.



Step 1 - Roles



\# Main Character = Developer (Moves with WASD, vacuums with the left mouse button)

\# Protected value = Energy (between 0 and max; IsBurnedOut is the calculated property)

\# Decreases it = Error (red error blocks)

\# Increases it = Coffee (coffee pickups)

\# Data Class = ErrorType(name, damage)



Step 2 - Inheritance



\# Base Class = 'Interactable' (shared touch code: 'OnTriggerEnter', 'GetComponent', 'Destroy')

\# Virtual Method = 'protected virtual void Apply(Developer dev)'

\# Child classes = 'Coffee' (adds energy) and 'Error' (removes energy), both override 'Apply' and call 'base.Apply()'

\# Protected field = 'displayName', set by each child in 'Start()'

