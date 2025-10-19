# Overlay Network Example (Docker Swarm)

## Description
Overlay network creates a **distributed network** that spans multiple Docker daemon hosts. It enables containers running on different physical/virtual machines to communicate securely. This is used in **Docker Swarm** mode for orchestrating services across a cluster.

## Features
- Multi-host networking (containers on different machines can communicate)
- Encrypted communication between nodes (optional)
- Service discovery and load balancing built-in
- Automatic routing mesh for published ports
- Scalability across multiple hosts

## Prerequisites
- Docker Swarm mode must be initialized
- At least one manager node
- Multiple nodes (optional, but recommended for true distributed testing)

## How to Run

### Step 1: Initialize Docker Swarm

```powershell
# Initialize swarm (creates a manager node)
docker swarm init

# If you have multiple machines, join them as worker nodes:
# On worker machines, run the command shown after swarm init:
# docker swarm join --token <token> <manager-ip>:2377

# Check swarm status
docker node ls
```

### Step 2: Build Images

```powershell
# Navigate to the overlay network folder
cd microservices\4-overlay-network

# Build the images
docker build -f Dockerfile.gateway -t gateway:overlay ..
docker build -f Dockerfile.product -t product-micro:overlay ..
```

### Step 3: Deploy Stack

```powershell
# Deploy the stack to swarm
docker stack deploy -c docker-compose.yml productstack

# List services
docker stack services productstack

# Check service details
docker service ls

# View service logs
docker service logs productstack_gateway
docker service logs productstack_product-micro
docker service logs productstack_mongodb
```

### Step 4: Scale Services

```powershell
# Scale gateway service
docker service scale productstack_gateway=3

# Scale product-micro service
docker service scale productstack_product-micro=4

# Check updated services
docker service ls
```

## Test the Services

```powershell
# Check Gateway health (load balanced across replicas)
curl http://localhost:5000/health

# Create a product
curl -X POST http://localhost:5000/api/products `
  -H "Content-Type: application/json" `
  -d '{"name":"Cloud Server","price":2999.99,"description":"Multi-host service","stock":100}'

# Get all products (requests automatically load balanced)
curl http://localhost:5000/api/products

# Test multiple times to see load balancing
for ($i=1; $i -le 5; $i++) { 
    curl http://localhost:5000/health
    Start-Sleep -Seconds 1
}
```

## Inspect Overlay Network

```powershell
# List overlay networks
docker network ls --filter driver=overlay

# Inspect the overlay network
docker network inspect productstack_overlay-network

# Check which containers are connected
docker network inspect productstack_overlay-network | Select-String "Name"

# View service tasks (replicas)
docker service ps productstack_gateway
docker service ps productstack_product-micro
```

## Clean Up

```powershell
# Remove the stack
docker stack rm productstack

# Wait for services to be removed (check with: docker service ls)
# Then leave swarm mode (WARNING: This removes all swarm data)
docker swarm leave --force
```

## Architecture
```
                        Docker Swarm Cluster
┌─────────────────────────────────────────────────────────────────┐
│                                                                   │
│  Manager Node                Worker Node 1         Worker Node 2 │
│  ┌──────────┐               ┌──────────┐          ┌──────────┐  │
│  │ Gateway  │               │ Gateway  │          │ Product  │  │
│  │ Replica1 │               │ Replica2 │          │ Micro R1 │  │
│  └────┬─────┘               └────┬─────┘          └────┬─────┘  │
│       │                          │                     │         │
│  ┌────┴─────────────────────────┴──────────────────────┴─────┐  │
│  │           Overlay Network (overlay-network)               │  │
│  │         Distributed across all nodes in the cluster       │  │
│  └────┬──────────────────────────────────────────────┬────────┘  │
│       │                                              │            │
│  ┌────┴─────┐                                   ┌────┴─────┐     │
│  │ Product  │                                   │ MongoDB  │     │
│  │ Micro R2 │                                   │          │     │
│  └──────────┘                                   └──────────┘     │
│                                                                   │
└─────────────────────────────────────────────────────────────────┘
         ↓
    Load Balancer (Routing Mesh)
         ↓
  Published Port 5000 (accessible from any node)
```

## Key Features Demonstrated

### 1. Service Discovery
- Services communicate using service names (e.g., `gateway` → `product-micro`)
- Built-in DNS resolution across the overlay network

### 2. Load Balancing
- Multiple replicas automatically load balanced
- Requests distributed across all healthy replicas

### 3. Routing Mesh
- Published ports accessible on ALL nodes in the swarm
- Automatic routing to appropriate container

### 4. High Availability
- If a container fails, it's automatically restarted
- If a node fails, services are rescheduled on healthy nodes

## Use Cases
- Multi-host microservices architectures
- Distributed applications across data centers
- High availability and fault tolerance requirements
- Horizontal scaling across multiple machines
- Production-grade container orchestration
- Geographic distribution of services

## Advanced: Multi-Node Setup

If you have multiple machines:

```powershell
# On Manager Node:
docker swarm init --advertise-addr <MANAGER-IP>

# Copy the join token shown, then on Worker Nodes:
docker swarm join --token <TOKEN> <MANAGER-IP>:2377

# Deploy stack on manager
docker stack deploy -c docker-compose.yml productstack

# Services will automatically distribute across nodes
docker service ps productstack_gateway
```
