# Deploying to DataMiner

`.github/workflows/deploy-to-dataminer.yml` builds the connector with the official Skyline CI/CD tools, uploads the `.dmprotocol` package to dataminer.services as a **volatile** artifact (it is not published to the Catalog) and deploys it to your DataMiner System.

The workflow uses the repository name for the package file and reads the connector name and version from `protocol.xml` at the repository root, so no connector-specific name needs to be configured in the workflow.

## When it runs

| Trigger | Version that is deployed |
| --- | --- |
| Push to `main` | `<Version in protocol.xml>_B<run number>`, for example `1.0.0.1_B7` |
| Push of a tag `A.B.C.D`, for example `1.0.0.2` | The tag, for example `1.0.0.2` |
| **Actions** > **Deploy to DataMiner** > **Run workflow** | Same rules as a push to the selected branch or tag |

Other branches, other tag formats and pull requests do not start a deployment. Deployments never overlap: a run waits for the running one to finish, and if several runs are waiting only the newest is kept. Re-running a run redeploys the same version.

To release with a tag:

```powershell
git tag 1.0.0.2
git push origin 1.0.0.2
```

To deploy on every push to any branch, replace `main` with `'**'` under `branches` in the workflow. To deploy on tags only, remove the `branches` entry.

## One-time setup

1. Create a DataMiner System key in the [Admin app](https://admin.dataminer.services): open the DataMiner System, go to **Keys** and select **New key**. Creating keys requires the Admin role on the system, and the system must be connected to dataminer.services.
2. Store the key as the repository secret `DATAMINER_DEPLOY_KEY`. From a clone of this repository, run `gh secret set DATAMINER_DEPLOY_KEY` (it prompts for the value), or use **Settings** > **Secrets and variables** > **Actions**.

Until the secret exists, every run stops at its first step with *DATAMINER_DEPLOY_KEY is missing*. The key is only available to that check and to the upload and deploy step, never to the build steps.

The Skyline tools are pinned in the `env` section of the workflow (`PACKAGER_VERSION`, `CATALOG_UPLOAD_VERSION`, `DEPLOY_VERSION`). Change the versions there to upgrade them.

## Troubleshooting

| Symptom | Cause and fix |
| --- | --- |
| *DATAMINER_DEPLOY_KEY is missing* | Add the secret, then re-run the failed run. |
| The upload or deploy is rejected | The key is invalid or belongs to another DataMiner System. Create a new key for the right system and update the secret. |
| The deploy times out after 900 seconds | The DataMiner System must be online and connected to dataminer.services. If it is only slow, raise `--deploy-timeout-in-seconds` in the workflow. |
| *Expected 1 package(s)* | The packaging step did not produce exactly one package. Check its log. |
| A tag does not start a run | Only tags with four numbers (`A.B.C.D`) are built. |
