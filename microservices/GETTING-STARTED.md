# 🚀 Getting Started Guide

This guide will walk you through running your first Docker network example in 5 minutes!

## Prerequisites Check

### 1. Docker Installation
```powershell
# Check Docker is installed
docker --version
# Expected output: Docker version 20.x.x or higher

# Check Docker is running
docker ps
# Should show running containers (or empty table, not an error)
```

### 2. Docker Compose Installation
```powershell
# Check Docker Compose is installed
docker-compose --version
# Expected output: docker-compose version 1.x.x or higher
```

If Docker is not installed:
- Download from: https://www.docker.com/products/docker-desktop
- Install Docker Desktop for Windows/Mac
- Restart your computer after installation

## 🎯 Your First Example: Bridge Network

Let's start with the **Bridge Network** - the easiest and most common network type!

### Step 1: Navigate to the Project

```powershell
# Open PowerShell
cd d:\Code\DockerLearn\microservices\1-bridge-network
```

### Step 2: Start the Services

```powershell
# Start all services in the background
docker-compose up -d

# You should see:
# Creating network "1-bridge-network_bridge-network" ... done
# Creating mongodb-bridge ... done
# Creating product-micro-bridge ... done
# Creating gateway-bridge ... done
```

### Step 3: Check Everything is Running

```powershell
# View running containers
docker-compose ps

# You should see 3 containers running:
# - gateway-bridge (port 5000)
# - product-micro-bridge (port 5001)
# - mongodb-bridge (port 27017)
```

### Step 4: Test the API

```powershell
# Test the health endpoint
curl http://localhost:5000/health

# You should see:
# {"status":"healthy","service":"Gateway"}
```

### Step 5: Create Your First Product

```powershell
# Create a product
curl -X POST http://localhost:5000/api/products `
  -H "Content-Type: application/json" `
  -d '{
    "name": "My First Product",
    "price": 99.99,
    "description": "Testing Docker networks!",
    "stock": 10
  }'

# You should see the created product with an _id
```

### Step 6: Get All Products

```powershell
# Retrieve all products
curl http://localhost:5000/api/products

# You should see your product in the array
```

### Step 7: Run the Test Script

```powershell
# Navigate back to the root
cd ..

# Run the automated test script
.\test-api.ps1

# You should see all tests pass with ✓ marks
```

### Step 8: View Logs (Optional)

```powershell
cd 1-bridge-network

# View logs from all services
docker-compose logs

# View logs from specific service
docker-compose logs gateway
docker-compose logs product-micro
docker-compose logs mongodb

# Follow logs in real-time
docker-compose logs -f gateway
```

### Step 9: Clean Up

```powershell
# Stop all services
docker-compose down

# You should see:
# Stopping gateway-bridge ... done
# Stopping product-micro-bridge ... done
# Stopping mongodb-bridge ... done
# Removing containers and networks...
```

## 🎉 Congratulations!

You've successfully:
- ✅ Started a Docker network with 3 services
- ✅ Tested inter-service communication
- ✅ Created and retrieved data from MongoDB
- ✅ Cleaned up resources

## 📚 What Did You Just Do?

```
┌─────────────────────────────────────────────────────┐
│                Your Computer                        │
│                                                     │
│  ┌───────────────────────────────────────────────┐ │
│  │        Docker Bridge Network                  │ │
│  │                                               │ │
│  │  ┌──────────┐    ┌──────────┐   ┌─────────┐ │ │
│  │  │ Gateway  │───►│ Product  │───►│ MongoDB │ │ │
│  │  │  :5000   │    │  Micro   │    │ :27017  │ │ │
│  │  └──────────┘    │  :5001   │    └─────────┘ │ │
│  │       ▲          └──────────┘                │ │
│  └───────┼────────────────────────────────────────┘ │
│          │                                           │
└──────────┼───────────────────────────────────────────┘
           │
      Your Browser / curl
```

**What happened:**
1. Docker created an isolated network called `bridge-network`
2. Three containers were started and connected to this network:
   - **MongoDB**: Database for storing products
   - **Product Micro**: Service that manages products
   - **Gateway**: API that exposes endpoints to you
3. Containers can communicate using container names as hostnames
4. You accessed the Gateway from your host machine via port 5000
5. Gateway called Product Micro, which called MongoDB

## 🔍 Troubleshooting

### Issue: Port Already in Use

**Error:** "Bind for 0.0.0.0:5000 failed: port is already allocated"

**Solution:**
```powershell
# Find what's using port 5000
netstat -ano | findstr :5000

# Kill the process (replace <PID> with the number from above)
taskkill /PID <PID> /F

# Or change the port in docker-compose.yml
# Change "5000:5000" to "5500:5000"
```

### Issue: Cannot Connect to Docker Daemon

**Error:** "Cannot connect to the Docker daemon"

**Solution:**
```powershell
# Make sure Docker Desktop is running
# Look for Docker icon in system tray
# If not running, start Docker Desktop from Start menu

# Restart Docker
Restart-Service docker
```

### Issue: Curl Command Not Found

**Solution:**
```powershell
# Use Invoke-RestMethod instead
Invoke-RestMethod -Uri http://localhost:5000/health

# Or install curl for Windows
# Or use a browser to visit http://localhost:5000/health
```

### Issue: Containers Not Communicating

**Solution:**
```powershell
# Check all containers are running
docker-compose ps

# Check logs for errors
docker-compose logs

# Restart everything
docker-compose down
docker-compose up -d
```

## ➡️ Next Steps

Now that you've mastered the Bridge network, try the other network types!

### Recommended Learning Path:

#### Level 1: Beginner
1. ✅ **Bridge Network** ← You are here!
2. 🔲 **Host Network** (./2-host-network)
3. 🔲 **None Network** (./3-none-network)

#### Level 2: Intermediate
4. 🔲 **Overlay Network** (./4-overlay-network)
   - Requires: `docker swarm init`
   - Multi-host networking

#### Level 3: Advanced (Linux Only)
5. 🔲 **Macvlan Network** (./5-macvlan-network)
6. 🔲 **IPvlan Network** (./6-ipvlan-network)

### Try the Host Network Next:

```powershell
# Navigate to host network example
cd ..\2-host-network

# Start services
docker-compose up -d

# Test (same commands as before)
curl http://localhost:5000/health

# Clean up
docker-compose down
```

## 📖 Additional Resources

- **Main README**: `../README.md` - Complete documentation
- **Network Comparison**: `../NETWORK-COMPARISON.md` - Quick reference
- **Test Script**: `../test-api.ps1` - Automated testing
- **Individual READMEs**: Each folder has detailed documentation

## 💡 Tips for Success

1. **Start Simple**: Master bridge network before moving to overlay/macvlan
2. **Read the Logs**: Use `docker-compose logs` to understand what's happening
3. **Clean Up**: Always run `docker-compose down` when done
4. **Experiment**: Modify the code and see what happens!
5. **Ask Questions**: Each README has troubleshooting sections

## 🎯 Quick Command Reference

```powershell
# Start services
docker-compose up -d

# View running containers
docker-compose ps

# View logs
docker-compose logs -f

# Stop services
docker-compose down

# Remove everything (including volumes)
docker-compose down -v

# Rebuild images
docker-compose build

# Restart a specific service
docker-compose restart gateway
```

## 🐛 Debug Commands

```powershell
# Check Docker networks
docker network ls

# Inspect a network
docker network inspect 1-bridge-network_bridge-network

# Execute command in container
docker exec gateway-bridge ping product-micro

# Check container IP address
docker inspect gateway-bridge | Select-String "IPAddress"

# View real-time container stats
docker stats
```

## 📝 Practice Exercises

Now that you have the basic setup working, try these exercises:

### Exercise 1: Modify Product Data
Create products with different data and verify they're stored in MongoDB.

### Exercise 2: Break and Fix
1. Stop the Product Micro container: `docker-compose stop product-micro`
2. Try to create a product (it should fail)
3. Check the Gateway logs to see the error
4. Restart Product Micro: `docker-compose start product-micro`
5. Try again (it should work)

### Exercise 3: Scale the Services
```powershell
# Scale Product Micro to 2 instances
docker-compose up -d --scale product-micro=2

# Test if load balancing works
curl http://localhost:5000/health
```

### Exercise 4: Explore the Network
```powershell
# Enter the gateway container
docker exec -it gateway-bridge sh

# Try to ping other services
ping product-micro
ping mongodb

# Exit the container
exit
```

## ✅ Success Checklist

Before moving to the next network type, make sure you can:

- [ ] Start all services with `docker-compose up -d`
- [ ] Successfully call the health endpoint
- [ ] Create a product via the API
- [ ] Retrieve products from the API
- [ ] View logs with `docker-compose logs`
- [ ] Clean up with `docker-compose down`
- [ ] Understand how containers communicate in a bridge network

---

**Ready for more? Check out the other network types!**

- 📘 [Complete Documentation](README.md)
- 📊 [Network Comparison](NETWORK-COMPARISON.md)
- 🧪 [Run Tests](test-api.ps1)
