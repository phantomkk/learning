# None Network Example

## Description
None network mode **disables all networking** for the container. The container is completely isolated with only a loopback interface (no external network access).

## Features
- Complete network isolation
- Maximum security (no network attack surface)
- Only loopback interface available
- Cannot communicate with other containers or external networks
- Useful for batch processing, security-sensitive tasks

## Important Notes
⚠️ **Microservices Won't Work**: Since our microservices require network communication (Gateway ↔ Product Micro ↔ MongoDB), they cannot function with `network_mode: none`.

This example demonstrates:
1. What happens when containers are isolated
2. A practical use case: batch processing with local file access only

## How to Run

```powershell
# Navigate to the none network folder
cd microservices\3-none-network

# Create data directory for batch processor
New-Item -ItemType Directory -Force -Path data

# Start all services
docker-compose up -d

# Check container status
docker-compose ps

# View logs (you'll see isolation messages)
docker-compose logs -f product-micro-isolated
docker-compose logs -f batch-processor

# Stop all services
docker-compose down
```

## Inspect Network Isolation

```powershell
# Check network configuration (only loopback)
docker exec product-micro-none ip addr
docker exec batch-processor-none ip addr

# Try to ping external hosts (will fail)
docker exec product-micro-none ping -c 3 google.com
# Error: ping: google.com: Temporary failure in name resolution

# Check that only loopback exists
docker inspect product-micro-none | Select-String "NetworkMode"
# Output: "NetworkMode": "none"
```

## Check Batch Processor Output

```powershell
# View the output file created by batch processor
Get-Content .\data\output.txt
```

## Architecture
```
┌──────────────────────┐     ┌──────────────────────┐     ┌──────────────────────┐
│ MongoDB Container    │     │ Product Micro        │     │ Batch Processor      │
│ network_mode: none   │     │ network_mode: none   │     │ network_mode: none   │
│                      │     │                      │     │                      │
│ Only: 127.0.0.1 (lo) │     │ Only: 127.0.0.1 (lo) │     │ Only: 127.0.0.1 (lo) │
│                      │     │                      │     │                      │
│ ❌ No external net   │     │ ❌ No external net   │     │ ✅ Volume access     │
└──────────────────────┘     └──────────────────────┘     └──────────────────────┘
        ↑                            ↑                            ↑
        └────────────────────────────┴────────────────────────────┘
                    No network connectivity between containers
```

## Practical Use Cases

### ✅ Good Use Cases:
- Batch processing jobs that only need local file access
- Security-sensitive computations with no external dependencies
- Data processing from mounted volumes
- Offline tasks (encryption, compression, format conversion)
- Testing network isolation scenarios

### ❌ Bad Use Cases:
- Web services or APIs
- Microservices requiring inter-service communication
- Applications needing database connections
- Containers requiring external API calls

## Example: Real-World Batch Processing

The `batch-processor` container demonstrates a practical use case:
- Processes files from a mounted volume
- No network access required
- Maximum security (isolated from network attacks)
- Writes results back to the volume
