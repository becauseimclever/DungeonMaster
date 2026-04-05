# DungeonMaster — Deploy Quickstart

This guide covers deploying DungeonMaster to the Raspberry Pi 5 via GitHub Actions.

---

## Prerequisites

### On GitHub (Required Secrets)

Configure the following secrets in your GitHub repository settings (`Settings → Secrets and variables → Actions → New repository secret`):

| Secret Name | Description | Example Value |
|---|---|---|
| `PI_HOST` | Raspberry Pi 5 IP address or hostname | `192.168.1.100` |
| `PI_USERNAME` | SSH username on the Pi 5 | `pi` |
| `PI_SSH_KEY` | Private SSH key for passwordless login | `-----BEGIN OPENSSH PRIVATE KEY-----...` |
| `PI_DEPLOY_PATH` | Deployment directory on Pi 5 | `/home/pi/dungeonmaster` |

**Tip:** Generate an SSH key pair on your local machine and add the public key to `~/.ssh/authorized_keys` on the Pi 5:

```bash
# On your local machine
ssh-keygen -t ed25519 -C "dungeonmaster-deploy"

# Copy the public key to Pi 5
ssh-copy-id -i ~/.ssh/id_ed25519.pub pi@192.168.1.100

# Add the PRIVATE key content to GitHub as PI_SSH_KEY secret
cat ~/.ssh/id_ed25519
```

### On the Raspberry Pi 5

1. **Install Docker and Docker Compose**  
   Follow the official Docker installation guide for Raspberry Pi OS.

2. **Create deployment directory**  
   ```bash
   mkdir -p /home/pi/dungeonmaster
   cd /home/pi/dungeonmaster
   ```

3. **Create `.env` file**  
   Create a `.env` file in the deployment directory with the following variables:

   ```env
   # PostgreSQL configuration
   POSTGRES_USER=dungeonmaster
   POSTGRES_PASSWORD=<strong-password-here>
   
   # Application database connection string
   CONNECTIONSTRINGS__APPDB=Host=postgres;Database=dungeonmaster;Username=dungeonmaster;Password=<strong-password-here>
   
   # Discord Bot Token (get from Discord Developer Portal)
   DISCORD_BOT_TOKEN=<your-discord-bot-token>
   
   # Ollama base URL (running on host machine)
   OLLAMA_BASE_URL=http://host.docker.internal:11434
   ```

   **Security Note:** Never commit this `.env` file to version control. It contains secrets.

4. **Copy `docker-compose.pi.yml` to the Pi**  
   The first deployment will pull this file automatically via the deploy workflow. Alternatively, copy it manually:
   
   ```bash
   scp docker-compose.pi.yml pi@192.168.1.100:/home/pi/dungeonmaster/
   ```

5. **Ensure Ollama is running on the host PC**  
   The application expects Ollama at `http://host.docker.internal:11434` by default. Verify it's accessible:
   
   ```bash
   curl http://localhost:11434/api/tags
   ```

---

## How to Deploy

### Automatic Deployment (via GitHub Actions)

1. **Tag a release**  
   DungeonMaster uses semantic versioning with MinVer. Create and push a tag starting with `v`:
   
   ```bash
   git tag v1.0.0
   git push origin v1.0.0
   ```

2. **Workflows triggered**  
   - `release.yml` — Creates a GitHub Release with changelog
   - `docker-build-publish.yml` — Builds multi-arch Docker images, publishes to GHCR, deploys to Pi 5

3. **Monitor the workflows**  
   Go to `Actions` tab in your GitHub repository and watch the workflow progress.

4. **Verify deployment**  
   Once the `deploy-pi` job completes:
   
   ```bash
   ssh pi@192.168.1.100
   cd /home/pi/dungeonmaster
   docker compose -f docker-compose.pi.yml ps
   ```
   
   You should see `dungeonmaster-api` and `dungeonmaster-postgres` running.

5. **Health check**  
   Access the health endpoint:
   
   ```bash
   curl http://192.168.1.100:8080/health
   ```

---

## Manual Deployment (without GitHub Actions)

If you need to deploy manually without pushing a tag:

1. **Build and publish locally**  
   ```bash
   dotnet publish src/DungeonMaster.Api/DungeonMaster.Api.csproj \
     --configuration Release \
     --output ./publish \
     /p:UseAppHost=false
   ```

2. **Build Docker image**  
   ```bash
   docker build -t ghcr.io/becauseimclever/dungeonmaster:manual -f Dockerfile.prebuilt .
   ```

3. **Push to GHCR**  
   ```bash
   echo $GITHUB_TOKEN | docker login ghcr.io -u USERNAME --password-stdin
   docker push ghcr.io/becauseimclever/dungeonmaster:manual
   ```

4. **SSH into Pi 5 and pull**  
   ```bash
   ssh pi@192.168.1.100
   cd /home/pi/dungeonmaster
   docker compose -f docker-compose.pi.yml pull
   docker compose -f docker-compose.pi.yml up -d
   ```

---

## Troubleshooting

### Deployment fails with "SSH connection refused"

- Verify `PI_HOST` secret is correct
- Check that the Pi 5 is reachable: `ping 192.168.1.100`
- Ensure SSH service is running on Pi 5: `sudo systemctl status ssh`
- Verify the SSH key is correctly added to `~/.ssh/authorized_keys` on Pi 5

### Container exits immediately

Check the logs:

```bash
docker compose -f docker-compose.pi.yml logs dungeonmaster-api
```

Common issues:
- Missing environment variables in `.env` file
- Database connection string is incorrect
- Ollama is not running or unreachable

### PostgreSQL healthcheck fails

```bash
docker compose -f docker-compose.pi.yml logs postgres
```

Ensure `POSTGRES_USER` and `POSTGRES_PASSWORD` are set correctly in `.env`.

### Ollama not accessible from container

Verify `host.docker.internal` resolves correctly:

```bash
docker compose -f docker-compose.pi.yml exec dungeonmaster-api ping host.docker.internal
```

If this fails, check that `extra_hosts` is configured in `docker-compose.pi.yml`.

---

## Version Tagging Strategy

DungeonMaster uses **MinVer** for automatic semantic versioning based on git tags.

- **Production release**: `v1.0.0`
- **Pre-release (beta)**: `v1.0.0-beta.1`
- **Pre-release (alpha)**: `v1.0.0-alpha.1`
- **Release candidate**: `v1.0.0-rc.1`

Pre-release tags are automatically marked as "pre-release" in GitHub Releases.

---

## CI/CD Workflow Summary

| Workflow | Trigger | Purpose |
|---|---|---|
| `ci.yml` | PR + push to `main` | Build, test, enforce coverage threshold |
| `docker-build-publish.yml` | `v*` tag + `workflow_dispatch` | Build multi-arch Docker images, publish to GHCR, deploy to Pi 5 |
| `release.yml` | `v*` tag | Generate changelog and create GitHub Release |

---

## Environment Variables Reference

### Application Runtime (Pi 5 `.env`)

| Variable | Required | Default | Description |
|---|---|---|---|
| `POSTGRES_USER` | Yes | — | PostgreSQL username |
| `POSTGRES_PASSWORD` | Yes | — | PostgreSQL password |
| `CONNECTIONSTRINGS__APPDB` | Yes | — | Full PostgreSQL connection string |
| `DISCORD_BOT_TOKEN` | Yes | — | Discord bot token from Developer Portal |
| `OLLAMA_BASE_URL` | No | `http://host.docker.internal:11434` | Base URL for Ollama HTTP API |
| `ASPNETCORE_ENVIRONMENT` | No | `Production` | ASP.NET Core environment |

### GitHub Actions Secrets

| Secret | Required | Description |
|---|---|---|
| `PI_HOST` | Yes | Raspberry Pi 5 IP or hostname |
| `PI_USERNAME` | Yes | SSH username |
| `PI_SSH_KEY` | Yes | Private SSH key (contents, not path) |
| `PI_DEPLOY_PATH` | Yes | Deployment directory on Pi 5 |

---

## Next Steps

After successful deployment:

1. Verify the API is responding: `curl http://<PI_HOST>:8080/health`
2. Register the Discord bot in your server using the OAuth2 URL from the Discord Developer Portal
3. Test the bot with a slash command in Discord
4. Monitor logs: `docker compose -f docker-compose.pi.yml logs -f dungeonmaster-api`

---

## Additional Resources

- [Docker Compose documentation](https://docs.docker.com/compose/)
- [GitHub Actions secrets](https://docs.github.com/en/actions/security-guides/encrypted-secrets)
- [Raspberry Pi Docker installation guide](https://docs.docker.com/engine/install/debian/)
- [Discord.Net documentation](https://docs.stillu.cc/)
