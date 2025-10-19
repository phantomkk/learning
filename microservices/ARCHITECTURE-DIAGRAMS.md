# Docker Network Architecture Diagrams

This document contains visual representations of all 6 Docker network types.

## Table of Contents
1. [Bridge Network](#1-bridge-network)
2. [Host Network](#2-host-network)
3. [None Network](#3-none-network)
4. [Overlay Network](#4-overlay-network)
5. [Macvlan Network](#5-macvlan-network)
6. [IPvlan Network](#6-ipvlan-network)

---

## 1. Bridge Network

### Architecture
```
┌────────────────────────────────────────────────────────────────┐
│                        Docker Host Machine                      │
│                                                                 │
│  External Network Access (localhost)                           │
│      ↓ Port 5000        ↓ Port 5001       ↓ Port 27017        │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │             Bridge Network (172.18.0.0/16)               │  │
│  │              (Custom: bridge-network)                     │  │
│  │                                                           │  │
│  │  ┌─────────────────┐       ┌─────────────────┐          │  │
│  │  │    Gateway      │       │  Product Micro  │          │  │
│  │  │   Container     │──────►│   Container     │          │  │
│  │  │                 │       │                 │          │  │
│  │  │  Internal IP:   │       │  Internal IP:   │          │  │
│  │  │  172.18.0.4     │       │  172.18.0.3     │          │  │
│  │  │                 │       │                 │──┐       │  │
│  │  │  Exposed: 5000  │       │  Exposed: 5001  │  │       │  │
│  │  └─────────────────┘       └─────────────────┘  │       │  │
│  │                                                  │       │  │
│  │                                                  ▼       │  │
│  │                            ┌─────────────────────────┐  │  │
│  │                            │   MongoDB Container     │  │  │
│  │                            │                         │  │  │
│  │                            │  Internal IP:           │  │  │
│  │                            │  172.18.0.2             │  │  │
│  │                            │                         │  │  │
│  │                            │  Exposed: 27017         │  │  │
│  │                            └─────────────────────────┘  │  │
│  │                                                          │  │
│  │  DNS Resolution:                                        │  │
│  │  - gateway → 172.18.0.4                                 │  │
│  │  - product-micro → 172.18.0.3                           │  │
│  │  - mongodb → 172.18.0.2                                 │  │
│  └──────────────────────────────────────────────────────────┘  │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘

Communication Flow:
User → localhost:5000 → Gateway Container → product-micro:5001 → mongodb:27017
```

### Key Features
- ✅ Isolation from host and other networks
- ✅ DNS-based service discovery
- ✅ Port mapping for external access
- ✅ Default Docker network type

---

## 2. Host Network

### Architecture
```
┌────────────────────────────────────────────────────────────────┐
│                        Docker Host Machine                      │
│                     Host Network Stack                          │
│                                                                 │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │              Shared Host Network                         │  │
│  │                                                           │  │
│  │  ╔═════════════════╗                                     │  │
│  │  ║    Gateway      ║                                     │  │
│  │  ║   Container     ║─────┐                               │  │
│  │  ║                 ║     │                               │  │
│  │  ║ Uses host       ║     │                               │  │
│  │  ║ network stack   ║     │                               │  │
│  │  ║ Port: 5000      ║     │                               │  │
│  │  ╚═════════════════╝     │                               │  │
│  │                          │                               │  │
│  │  ╔═════════════════╗     │                               │  │
│  │  ║ Product Micro   ║◄────┘                               │  │
│  │  ║   Container     ║─────┐                               │  │
│  │  ║                 ║     │                               │  │
│  │  ║ Uses host       ║     │                               │  │
│  │  ║ network stack   ║     │                               │  │
│  │  ║ Port: 5001      ║     │                               │  │
│  │  ╚═════════════════╝     │                               │  │
│  │                          │                               │  │
│  │  ╔═════════════════╗     │                               │  │
│  │  ║   MongoDB       ║◄────┘                               │  │
│  │  ║   Container     ║                                     │  │
│  │  ║                 ║                                     │  │
│  │  ║ Uses host       ║                                     │  │
│  │  ║ network stack   ║                                     │  │
│  │  ║ Port: 27018     ║                                     │  │
│  │  ╚═════════════════╝                                     │  │
│  │                                                           │  │
│  │  All containers communicate via localhost                │  │
│  │  No network isolation                                    │  │
│  └──────────────────────────────────────────────────────────┘  │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘

Communication Flow:
User → localhost:5000 → Gateway → localhost:5001 → localhost:27018
```

### Key Features
- ❌ No network isolation
- ✅ Maximum performance (no NAT)
- ❌ Port conflicts possible
- ⚠️ Limited support on Windows/Mac

---

## 3. None Network

### Architecture
```
┌────────────────────────────────────────────────────────────────┐
│                        Docker Host Machine                      │
│                                                                 │
│  ┌──────────────────┐   ┌──────────────────┐   ┌────────────┐ │
│  │    Gateway       │   │  Product Micro   │   │  MongoDB   │ │
│  │   Container      │   │   Container      │   │  Container │ │
│  │                  │   │                  │   │            │ │
│  │  ╔════════════╗  │   │  ╔════════════╗  │   │ ╔════════╗ │ │
│  │  ║ Loopback   ║  │   │  ║ Loopback   ║  │   │ ║Loopback║ │ │
│  │  ║ 127.0.0.1  ║  │   │  ║ 127.0.0.1  ║  │   │ ║127.0.0.║ │ │
│  │  ║            ║  │   │  ║            ║  │   │ ║  .1    ║ │ │
│  │  ║ Only!      ║  │   │  ║ Only!      ║  │   │ ║ Only!  ║ │ │
│  │  ╚════════════╝  │   │  ╚════════════╝  │   │ ╚════════╝ │ │
│  │                  │   │                  │   │            │ │
│  │     ❌ No        │   │     ❌ No        │   │   ❌ No    │ │
│  │   Network        │   │   Network        │   │  Network   │ │
│  │  Interfaces      │   │  Interfaces      │   │ Interfaces │ │
│  └──────────────────┘   └──────────────────┘   └────────────┘ │
│                                                                 │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │        Batch Processor (Practical Use Case)              │  │
│  │                                                           │  │
│  │  ╔═══════════════════════════════════════════════════╗   │  │
│  │  ║  Container                                        ║   │  │
│  │  ║  - No network access                              ║   │  │
│  │  ║  - Reads from mounted volume                      ║   │  │
│  │  ║  - Processes data                                 ║   │  │
│  │  ║  - Writes to mounted volume                       ║   │  │
│  │  ║                                                    ║   │  │
│  │  ║  Volume: /app/data ◄──► Host: ./data             ║   │  │
│  │  ╚═══════════════════════════════════════════════════╝   │  │
│  └──────────────────────────────────────────────────────────┘  │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘

Communication Flow:
❌ No communication possible
✅ Volume access only
```

### Key Features
- ✅ Complete isolation
- ✅ Maximum security
- ❌ No inter-container communication
- ✅ Good for batch processing

---

## 4. Overlay Network (Docker Swarm)

### Architecture
```
Docker Swarm Cluster
┌─────────────────────────────────────────────────────────────────┐
│                                                                  │
│  ┌──────────────────────┐        ┌──────────────────────┐      │
│  │   Manager Node       │        │   Worker Node 1      │      │
│  │   (192.168.1.10)     │        │   (192.168.1.11)     │      │
│  │                      │        │                      │      │
│  │  ┌────────────────┐  │        │  ┌────────────────┐  │      │
│  │  │   Gateway      │  │        │  │   Gateway      │  │      │
│  │  │   Replica 1    │  │        │  │   Replica 2    │  │      │
│  │  └───────┬────────┘  │        │  └────────┬───────┘  │      │
│  │          │           │        │           │          │      │
│  │  ┌───────┴────────┐  │        │  ┌────────┴───────┐  │      │
│  │  │ MongoDB        │  │        │  │ Product Micro  │  │      │
│  │  │                │  │        │  │ Replica 1      │  │      │
│  │  └───────┬────────┘  │        │  └────────┬───────┘  │      │
│  │          │           │        │           │          │      │
│  └──────────┼───────────┘        └───────────┼──────────┘      │
│             │                                │                 │
│             │    Overlay Network Layer      │                 │
│             │    (Encrypted Tunnel)         │                 │
│  ┌──────────▼──────────────────────────────▼──────────┐      │
│  │        Distributed Overlay Network                 │      │
│  │           overlay-network (10.0.0.0/24)            │      │
│  │                                                     │      │
│  │  Service Discovery:                                │      │
│  │  - gateway → Load balanced to all replicas         │      │
│  │  - product-micro → Load balanced to all replicas   │      │
│  │  - mongodb → Routed to single instance             │      │
│  └─────────────────────────────────────────────────────┘      │
│                                                                 │
│  ┌──────────────────────┐                                      │
│  │   Worker Node 2      │                                      │
│  │   (192.168.1.12)     │                                      │
│  │                      │                                      │
│  │  ┌────────────────┐  │                                      │
│  │  │ Product Micro  │  │                                      │
│  │  │ Replica 2      │  │                                      │
│  │  └────────┬───────┘  │                                      │
│  │           │          │                                      │
│  └───────────┼──────────┘                                      │
│              │                                                  │
│   ┌──────────▼───────────────────┐                             │
│   │  Routing Mesh (Ingress)      │                             │
│   │  Published Port: 5000        │                             │
│   │  Accessible on ANY node      │                             │
│   └──────────────────────────────┘                             │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘

External Access:
User → Any Node IP:5000 → Routing Mesh → Gateway Replica (Load Balanced)
```

### Key Features
- ✅ Multi-host networking
- ✅ Built-in load balancing
- ✅ Service discovery
- ✅ Automatic routing mesh
- ⚠️ Requires Docker Swarm

---

## 5. Macvlan Network

### Architecture
```
Physical Network (192.168.1.0/24)
├── Router/Gateway (192.168.1.1)
├── Your Computer (192.168.1.10)
├── Printer (192.168.1.20)
├── Phone (192.168.1.30)
│
└── Docker Host (192.168.1.50)
    │
    ├── Physical NIC (eth0)
    │   MAC: aa:bb:cc:dd:ee:ff
    │
    └─┬─ Macvlan Network
      │
      ├── Gateway Container (192.168.1.132)
      │   MAC: 02:42:c0:a8:01:84
      │   └─ Appears as physical device on network
      │
      ├── Product Micro Container (192.168.1.131)
      │   MAC: 02:42:c0:a8:01:83
      │   └─ Appears as physical device on network
      │
      └── MongoDB Container (192.168.1.130)
          MAC: 02:42:c0:a8:01:82
          └─ Appears as physical device on network

┌────────────────────────────────────────────────────────┐
│         Network Switch / Router View                   │
│                                                        │
│  Device List:                                          │
│  ┌──────────────────────────────────────────────────┐ │
│  │ 192.168.1.1   - Router                           │ │
│  │ 192.168.1.10  - Computer                         │ │
│  │ 192.168.1.50  - Docker Host                      │ │
│  │ 192.168.1.130 - Container (MongoDB)     ◄─────┐  │ │
│  │ 192.168.1.131 - Container (Product)    ◄────┐ │  │ │
│  │ 192.168.1.132 - Container (Gateway)    ◄───┐│ │  │ │
│  └─────────────────────────────────────────────┼┼─┼──┘ │
│                                                │││ │    │
│  Each container appears as a physical device  │││ │    │
│  with its own MAC address                     │││ │    │
└───────────────────────────────────────────────┴┴┴─┴────┘

Communication Flow:
Laptop on network → 192.168.1.132:5000 (Gateway) → Direct communication
No port mapping needed!
```

### Key Features
- ✅ Each container = unique MAC address
- ✅ Appears as physical device
- ✅ Direct Layer 2 access
- ❌ Linux only
- ⚠️ Requires promiscuous mode

---

## 6. IPvlan Network

### L2 Mode Architecture
```
Physical Network (192.168.1.0/24)
└── Docker Host
    └── Physical NIC (eth0)
        MAC: aa:bb:cc:dd:ee:ff (Single MAC)
        │
        └─┬─ IPvlan L2 Network
          │   All containers share parent's MAC
          │
          ├── Gateway Container (192.168.1.162)
          │   MAC: aa:bb:cc:dd:ee:ff (shared)
          │   └─ Same MAC, different IP
          │
          ├── Product Micro Container (192.168.1.161)
          │   MAC: aa:bb:cc:dd:ee:ff (shared)
          │   └─ Same MAC, different IP
          │
          └── MongoDB Container (192.168.1.160)
              MAC: aa:bb:cc:dd:ee:ff (shared)
              └─ Same MAC, different IP

┌────────────────────────────────────────────────┐
│        MAC Address Comparison                  │
│                                                │
│  Macvlan:                                      │
│  ┌─────────┐  ┌─────────┐  ┌─────────┐       │
│  │ MAC: 01 │  │ MAC: 02 │  │ MAC: 03 │       │
│  └─────────┘  └─────────┘  └─────────┘       │
│                                                │
│  IPvlan:                                       │
│  ┌─────────┐  ┌─────────┐  ┌─────────┐       │
│  │ MAC: XX │  │ MAC: XX │  │ MAC: XX │       │
│  └─────────┘  └─────────┘  └─────────┘       │
│                                                │
│  Same MAC address for all!                    │
└────────────────────────────────────────────────┘
```

### L3 Mode Architecture
```
External Network (192.168.1.0/24)
└── Docker Host (192.168.1.50)
    └── Physical NIC (eth0)
        │
        ├─► Layer 3 Routing ◄─
        │
        └─┬─ IPvlan L3 Network
          │   (Separate Subnet: 192.168.100.0/24)
          │
          ├── Gateway Container (192.168.100.132)
          │   └─ Routed via Docker host
          │
          ├── Product Micro Container (192.168.100.131)
          │   └─ Routed via Docker host
          │
          └── MongoDB Container (192.168.100.130)
              └─ Routed via Docker host

┌─────────────────────────────────────────────┐
│         Routing Table                       │
│                                             │
│  192.168.1.0/24    → External Network      │
│  192.168.100.0/24  → Container Network     │
│                      (via Docker Host)     │
│                                             │
│  Docker performs routing between subnets   │
└─────────────────────────────────────────────┘
```

### Key Features
- ✅ Shared MAC address (more efficient)
- ✅ Full IP control
- ✅ L2 mode: Same subnet
- ✅ L3 mode: Separate subnet with routing
- ❌ Linux only (kernel 4.2+)
- ✅ Better for VLAN environments

---

## Communication Flow Comparison

### 1. Bridge Network Flow
```
User Request
    │
    ▼
[localhost:5000] ← Port mapping
    │
    ▼
[Gateway Container] ← Bridge network
    │
    ▼
[Product Micro] ← Service name resolution
    │
    ▼
[MongoDB] ← Service name resolution
```

### 2. Host Network Flow
```
User Request
    │
    ▼
[localhost:5000] ← No port mapping
    │
    ▼
[Gateway] ← Host network stack
    │
    ▼
[localhost:5001] ← Direct localhost
    │
    ▼
[Product Micro] ← Host network stack
    │
    ▼
[localhost:27018] ← Direct localhost
    │
    ▼
[MongoDB]
```

### 3. Overlay Network Flow
```
User Request (Any Node)
    │
    ▼
[Routing Mesh] ← Ingress network
    │
    ▼
[Gateway Replica X] ← Load balanced
    │
    ▼
[Product Micro] ← Service discovery
    │
    ▼
[MongoDB] ← Overlay network routing
```

### 4. Macvlan Network Flow
```
User Request (From network)
    │
    ▼
[192.168.1.132:5000] ← Direct IP
    │
    ▼
[Gateway] ← Physical network
    │
    ▼
[192.168.1.131:5001] ← Direct IP
    │
    ▼
[Product Micro] ← Physical network
    │
    ▼
[192.168.1.130:27017] ← Direct IP
    │
    ▼
[MongoDB]
```

---

## Network Isolation Levels

```
┌─────────────────────────────────────────────────┐
│  Isolation Level (High to Low)                  │
│                                                  │
│  ████████████████████ None     (100%)           │
│  ████████████████     Bridge   (80%)            │
│  ██████████████       Overlay  (70%)            │
│  █████████            IPvlan   (45%)            │
│  ████████             Macvlan  (40%)            │
│  ██                   Host     (10%)            │
│                                                  │
└─────────────────────────────────────────────────┘
```

## Performance Comparison

```
┌─────────────────────────────────────────────────┐
│  Performance (Throughput)                        │
│                                                  │
│  ████████████████████ Host     (100%)           │
│  ███████████████████  Macvlan  (95%)            │
│  ███████████████████  IPvlan   (95%)            │
│  ████████████████     Bridge   (80%)            │
│  ███████████          Overlay  (55%)            │
│  N/A                  None                      │
│                                                  │
└─────────────────────────────────────────────────┘
```

---

## Summary Table

| Network | Containers Per Host | Cross-Host | IP Assignment | MAC Assignment |
|---------|---------------------|------------|---------------|----------------|
| Bridge | Isolated subnet | ❌ | DHCP (Docker) | Unique (hidden) |
| Host | Host network | ❌ | Host's IP | Host's MAC |
| None | No network | ❌ | 127.0.0.1 only | N/A |
| Overlay | Distributed subnet | ✅ | DHCP (Docker) | Unique (hidden) |
| Macvlan | Physical network | ❌ | DHCP or Static | Unique |
| IPvlan | Physical/Virtual | ❌ | DHCP or Static | Shared |

---

For hands-on examples, see the implementation folders and README files!
