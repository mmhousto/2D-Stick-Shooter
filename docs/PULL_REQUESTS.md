# Pull requests into main

Every change reaches `main` through a pull request that passes the checks and is approved by the owner (`.github/CODEOWNERS`).

| Check | What it catches | Needs Unity |
|---|---|---|
| Project checks | Missing or doubled `.meta` files, merge conflicts, packages out of step, broken build list, leaked keys | No |
| Level tests | Levels that cannot be finished, doors without a purpose, holes in walls | No |
| Unity tests | Code that does not compile in Unity, failing EditMode tests | Yes, off for now |

Run the first two yourself:

```bash
python3 .github/scripts/check_project.py
```

```bash
dotnet test Tools/LevelTests
```

## Turning on the Unity tests

Until this is on, **no check compiles the game scripts**. Open the project in Unity before approving.

1. Follow [GameCI's activation guide](https://game.ci/docs/github/activation) to get a license file.
2. In the repository settings, under Secrets and variables > Actions, add the secrets `UNITY_LICENSE`, `UNITY_EMAIL` and `UNITY_PASSWORD`. Never commit them.
3. In the same place under Variables, add `UNITY_CI` with the value `true`.
4. Once it has passed on a pull request, add `Unity tests` to the required checks of the ruleset.

GameCI needs a Docker image for the exact Unity version in `ProjectSettings/ProjectVersion.txt`. New versions can take a while to appear.

Pull requests from forks never run this check, so strangers cannot reach the license.

## Turning on the rules for main

GitHub only enforces the above once these two rulesets are active:

1. Open the repository's Settings > Rules > Rulesets > New ruleset > **Import a ruleset**.
2. Import `.github/rulesets/main-checks.json` and choose Create. Nobody can skip this one, not even the owner.
3. Do the same with `.github/rulesets/main-owner-approval.json`.

GitHub does not let anyone approve their own pull request. So the second ruleset lets the repository admin, which is only the owner, merge without that approval. Everyone else needs it.

Also check Settings > Actions > General: workflow permissions on read-only, and "Allow GitHub Actions to create and approve pull requests" off.
