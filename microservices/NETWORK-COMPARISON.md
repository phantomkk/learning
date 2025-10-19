# Docker Network Types - Quick Reference Guide

## 🔍 At-a-Glance Comparison

| Feature | Bridge | Host | None | Overlay | Macvlan | IPvlan |
|---------|--------|------|------|---------|---------|--------|
| **Isolation** | ✅ Good | ❌ None | ✅✅ Complete | ✅ Good | ⚠️ Medium | ⚠️ Medium |
| **Performance** | ⭐⭐⭐ | ⭐⭐⭐⭐⭐ | N/A | ⭐⭐⭐ | ⭐⭐⭐⭐ | ⭐⭐⭐⭐ |
| **Multi-host** | ❌ | ❌ | ❌ | ✅ | ❌ | ❌ |
| **Port Mapping** | ✅ Required | ❌ Not needed | N/A | ✅ Required | ❌ Not needed | ❌ Not needed |
| **Windows/Mac** | ✅ | ⚠️ Limited | ✅ | ✅ | ❌ | ❌ |
| **Linux** | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| **Complexity** | 🟢 Easy | 🟢 Easy | 🟢 Easy | 🟡 Medium | 🔴 Hard | 🔴 Hard |
| **DNS Resolution** | ✅ | ⚠️ Host DNS | ❌ | ✅ | ⚠️ Manual | ⚠️ Manual |
| **Default** | ✅ Yes | ❌ | ❌ | ❌ | ❌ | ❌ |

## 📊 Network Characteristics

### 🌉 Bridge Network
```
┌─────────────────────────────────────────┐
│           Docker Host                   │
│  ┌───────────────────────────────────┐  │
│  │   Bridge Network (docker0)        │  │
│  │   ┌──────────┐    ┌──────────┐   │  │
│  │   │Container1│───►│Container2│   │  │
│  │   └──────────┘    └──────────┘   │  │
│  └───────────────────────────────────┘  │
│            ▲                             │
│            │ NAT/Port Mapping            │
└────────────┼─────────────────────────────┘
             │
        External Network
```

**Key Points:**
- Default network driver
- Containers on same bridge can communicate
- DNS-based service discovery (by container name)
- Port mapping required for external access
- Isolated from other bridge networks

**Best for:** Development, testing, single-host applications

---

### 🏠 Host Network
```
┌─────────────────────────────────────────┐
│           Docker Host Network           │
│                                         │
│  Container1 ──┐                         │
│               ├─► Host Network Stack   │
│  Container2 ──┘                         │
│            ▲                             │
│            │ Direct Access               │
└────────────┼─────────────────────────────┘
             │
        External Network
```

**Key Points:**
- No network isolation
- Container shares host's network
- No port mapping needed
- Best performance (no NAT overhead)
- Port conflicts possible

**Best for:** Performance-critical apps, monitoring tools

---

### 🚫 None Network
```
┌─────────────────────────────────────────┐
│           Docker Host                   │
│                                         │
│  ┌──────────────┐   ┌──────────────┐   │
│  │  Container1  │   │  Container2  │   │
│  │              │   │              │   │
│  │ 127.0.0.1 ⚠️  │   │ 127.0.0.1 ⚠️  │   │
│  │ No Network   │   │ No Network   │   │
│  └──────────────┘   └──────────────┘   │
│         ❌                ❌              │
└─────────────────────────────────────────┘
     No External Network Access
```

**Key Points:**
- Complete network isolation
- Only loopback interface (127.0.0.1)
- Maximum security
- No container-to-container communication
- No external connectivity

**Best for:** Batch jobs, offline processing, security-sensitive tasks

---

### ☁️ Overlay Network (Docker Swarm)
```
┌──────────────────┐     ┌──────────────────┐
│  Host 1          │     │  Host 2          │
│  ┌────────────┐  │     │  ┌────────────┐  │
│  │ Container1 │  │     │  │ Container3 │  │
│  └──────┬─────┘  │     │  └──────┬─────┘  │
│         │        │     │         │        │
│  ┌──────┴─────┐  │     │  ┌──────┴─────┐  │
│  │  Overlay   │◄─┼─────┼─►│  Overlay   │  │
│  │  Network   │  │     │  │  Network   │  │
│  └──────┬─────┘  │     │  └──────┬─────┘  │
│         │        │     │         │        │
│  ┌──────┴─────┐  │     │  ┌──────┴─────┐  │
│  │ Container2 │  │     │  │ Container4 │  │
│  └────────────┘  │     │  └────────────┘  │
└──────────────────┘     └──────────────────┘
```

**Key Points:**
- Multi-host networking
- Requires Docker Swarm
- Encrypted inter-host communication (optional)
- Built-in load balancing
- Service discovery across hosts

**Best for:** Production clusters, distributed apps, scaling

---

### 🔌 Macvlan Network
```
Physical Network (192.168.1.0/24)
      │
      ├── Router (192.168.1.1)
      ├── Computer (192.168.1.10)
      │
      ├── Container1 (192.168.1.130)
      │   MAC: aa:bb:cc:dd:ee:01
      │
      ├── Container2 (192.168.1.131)
      │   MAC: aa:bb:cc:dd:ee:02
      │
      └── Container3 (192.168.1.132)
          MAC: aa:bb:cc:dd:ee:03

Containers appear as physical devices
```

**Key Points:**
- Each container gets unique MAC address
- Containers appear as physical devices on network
- Direct Layer 2 connectivity
- No port mapping needed
- Requires Linux and promiscuous mode

**Best for:** Legacy apps, network appliances, physical device simulation

---

### 🎯 IPvlan Network

#### L2 Mode (Layer 2)
```
Physical Network (192.168.1.0/24)
      │
Parent NIC (eth0)
MAC: aa:bb:cc:dd:ee:ff
      │
      ├── Container1 (192.168.1.160)
      │   MAC: aa:bb:cc:dd:ee:ff (shared)
      │
      ├── Container2 (192.168.1.161)
      │   MAC: aa:bb:cc:dd:ee:ff (shared)
      │
      └── Container3 (192.168.1.162)
          MAC: aa:bb:cc:dd:ee:ff (shared)

All containers share same MAC address
```

#### L3 Mode (Layer 3)
```
Physical Network (192.168.1.0/24)
      │
   Docker Host
      │
   Routing
      │
Container Subnet (192.168.100.0/24)
      │
      ├── Container1 (192.168.100.130)
      ├── Container2 (192.168.100.131)
      └── Container3 (192.168.100.132)

Separate subnet with routing
```

**Key Points:**
- Shares MAC address (unlike macvlan)
- Full IP addressing control
- Two modes: L2 (switching) and L3 (routing)
- Better for VLAN environments
- Requires Linux kernel 4.2+

**Best for:** VLAN tagging, complex routing, multi-tenant environments

---

## 🎯 Decision Tree

```
Start Here
    │
    ├─ Need networking at all?
    │  ├─ NO  → None Network
    │  └─ YES → Continue
    │
    ├─ Multiple physical hosts?
    │  ├─ YES → Overlay Network (requires Swarm)
    │  └─ NO  → Continue
    │
    ├─ Need maximum performance?
    │  ├─ YES → Host Network
    │  └─ NO  → Continue
    │
    ├─ Running on Linux?
    │  ├─ NO  → Bridge Network
    │  └─ YES → Continue
    │
    ├─ Need physical network presence?
    │  ├─ NO  → Bridge Network
    │  └─ YES → Continue
    │
    ├─ Need unique MAC addresses?
    │  ├─ YES → Macvlan Network
    │  └─ NO  → IPvlan Network
```

## 💡 Common Scenarios

### Scenario 1: Local Development
**Recommendation:** Bridge Network
- Easy setup with docker-compose
- Good isolation
- Service discovery built-in

### Scenario 2: Production Cluster
**Recommendation:** Overlay Network
- Multi-host support
- Load balancing
- Service scaling

### Scenario 3: High-Performance API
**Recommendation:** Host Network
- Lowest latency
- Maximum throughput
- Direct host access

### Scenario 4: Security-Sensitive Processing
**Recommendation:** None Network
- Complete isolation
- No network attack surface
- Process local files only

### Scenario 5: Legacy Application Migration
**Recommendation:** Macvlan or IPvlan
- Physical device simulation
- Direct network access
- No application changes needed

### Scenario 6: Multi-Tenant Environment
**Recommendation:** IPvlan (L3 mode)
- VLAN support
- Routing flexibility
- Better isolation

## 📈 Performance Comparison

**Throughput (Higher is Better):**
```
Host     ████████████████████ 100%
Macvlan  ███████████████████  95%
IPvlan   ███████████████████  95%
Bridge   ████████████████     80%
Overlay  ███████████          55% (encrypted)
None     N/A
```

**Latency (Lower is Better):**
```
Host     ▓ 1ms
Macvlan  ▓▓ 2ms
IPvlan   ▓▓ 2ms
Bridge   ▓▓▓ 3ms
Overlay  ▓▓▓▓▓▓ 6ms (encrypted)
None     N/A
```

## 🔒 Security Comparison

**Isolation (Higher is Better):**
```
None     ████████████████████ 100% (complete)
Bridge   ███████████████      75% (network isolation)
Overlay  ██████████████       70% (network isolation)
IPvlan   ██████████           50% (IP isolation)
Macvlan  █████████            45% (MAC isolation)
Host     ▓                    5% (no isolation)
```

## 🛠️ Configuration Complexity

**Setup Difficulty:**
```
Bridge   🟢 Easy      - docker-compose up
Host     🟢 Easy      - network_mode: host
None     🟢 Easy      - network_mode: none
Overlay  🟡 Medium    - Requires Swarm init
Macvlan  🔴 Hard      - Network config, Linux only
IPvlan   🔴 Hard      - Advanced config, Linux only
```

## 📋 Quick Command Reference

### Bridge
```bash
# Create custom bridge
docker network create my-bridge

# Run container
docker run --network my-bridge myimage
```

### Host
```bash
# Run with host network
docker run --network host myimage
```

### None
```bash
# Run with no network
docker run --network none myimage
```

### Overlay
```bash
# Initialize swarm
docker swarm init

# Create overlay
docker network create -d overlay my-overlay

# Deploy service
docker service create --network my-overlay myimage
```

### Macvlan
```bash
# Create macvlan
docker network create -d macvlan \
  --subnet=192.168.1.0/24 \
  --gateway=192.168.1.1 \
  -o parent=eth0 my-macvlan

# Run container
docker run --network my-macvlan --ip 192.168.1.100 myimage
```

### IPvlan
```bash
# Create ipvlan (L2)
docker network create -d ipvlan \
  --subnet=192.168.1.0/24 \
  -o parent=eth0 \
  -o ipvlan_mode=l2 my-ipvlan

# Run container
docker run --network my-ipvlan --ip 192.168.1.100 myimage
```

## 🎓 Summary

- **Bridge**: Default choice for single-host applications
- **Host**: When you need maximum performance
- **None**: For isolated batch processing
- **Overlay**: Multi-host production deployments
- **Macvlan**: Legacy apps needing physical presence (Linux)
- **IPvlan**: Advanced networking with IP control (Linux)

**Most Common Usage:**
1. 🥇 **Bridge** - 70% of use cases
2. 🥈 **Overlay** - 20% of use cases (production)
3. 🥉 **Host** - 5% of use cases (performance)
4. Others - 5% (specialized scenarios)

---

For detailed examples and implementations, see the main README.md and individual network type folders!
