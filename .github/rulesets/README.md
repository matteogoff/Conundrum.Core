# Branch rulesets

Source of truth for the repository rulesets applied in GitHub. Edit the JSON here, then re-apply.

| File | Branch | Rules |
| --- | --- | --- |
| `main.json` | `main` (default) | No deletion or force-push. Changes arrive by pull request only, review threads must be resolved, and the **CI passed** check from `.github/workflows/ci.yml` must succeed on an up-to-date branch. |
| `dev.json` | `dev` | No deletion or force-push. Direct pushes are allowed so day-to-day work is not blocked; CI still runs on every push. |

Nobody bypasses these rules, including admins. `main.json` requires zero approving reviews so a solo
maintainer can merge their own PR once CI is green; raise `required_approving_review_count` when
there is a second reviewer.

## Apply

```bash
# First time: create
gh api --method POST repos/matteogoff/Conundrum.Core/rulesets --input .github/rulesets/main.json
gh api --method POST repos/matteogoff/Conundrum.Core/rulesets --input .github/rulesets/dev.json

# Later: find the id, then update in place
gh api repos/matteogoff/Conundrum.Core/rulesets --jq '.[] | {id, name}'
gh api --method PUT repos/matteogoff/Conundrum.Core/rulesets/<id> --input .github/rulesets/main.json
```

`integration_id` 15368 is the GitHub Actions app, so only the workflow can satisfy the check.
