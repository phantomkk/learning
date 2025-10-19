#!/usr/bin/env bash

# Macvlan Network Setup Script for Linux
# This script creates a macvlan network and runs containers

# IMPORTANT: Update these values for your network
PARENT_INTERFACE="eth0"        # Your physical network interface (use: ip addr)
SUBNET="192.168.1.0/24"        # Your network subnet
GATEWAY="192.168.1.1"          # Your network gateway
IP_RANGE="192.168.1.128/25"   # IP range for containers (non-overlapping with DHCP)

# Create macvlan network
echo "Creating macvlan network..."
docker network create -d macvlan \
  --subnet=$SUBNET \
  --gateway=$GATEWAY \
  --ip-range=$IP_RANGE \
  -o parent=$PARENT_INTERFACE \
  macvlan-network

# Build images
echo "Building images..."
docker build -f Dockerfile.gateway -t gateway:macvlan ..
docker build -f Dockerfile.product -t product-micro:macvlan ..

# Run MongoDB
echo "Starting MongoDB..."
docker run -d \
  --name mongodb-macvlan \
  --network macvlan-network \
  --ip 192.168.1.130 \
  -v mongo-data-macvlan:/data/db \
  mongo:7.0

sleep 5

# Run Product Micro
echo "Starting Product Micro..."
docker run -d \
  --name product-micro-macvlan \
  --network macvlan-network \
  --ip 192.168.1.131 \
  -e MONGO_HOST=192.168.1.130 \
  -e MONGO_PORT=27017 \
  product-micro:macvlan

sleep 3

# Run Gateway
echo "Starting Gateway..."
docker run -d \
  --name gateway-macvlan \
  --network macvlan-network \
  --ip 192.168.1.132 \
  -e PRODUCT_MICRO_HOST=192.168.1.131 \
  -e PRODUCT_MICRO_PORT=5001 \
  gateway:macvlan

echo ""
echo "Macvlan network setup complete!"
echo "Containers are accessible at:"
echo "  - Gateway: http://192.168.1.132:5000"
echo "  - Product Micro: http://192.168.1.131:5001"
echo "  - MongoDB: 192.168.1.130:27017"
echo ""
echo "Test from another machine on the same network:"
echo "  curl http://192.168.1.132:5000/health"
