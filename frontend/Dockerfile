# Frontend Dockerfile — Multi-stage build for React app.
#
# WHAT'S A MULTI-STAGE BUILD?
# Instead of one big image with Node.js AND all the build tools (huge!),
# we split into two stages:
#   Stage 1 (Build): Use Node.js to compile TypeScript, bundle React, etc.
#   Stage 2 (Production): Use tiny nginx to serve the static HTML/CSS/JS files.
# The final image is ~25MB instead of ~1GB. Much faster to deploy!

# ============================
# STAGE 1: BUILD
# ============================
FROM node:18-alpine AS build

# Set working directory inside the container.
WORKDIR /app

# Copy package files FIRST (Docker layer caching trick).
# If package.json hasn't changed, Docker reuses the cached npm install layer.
# This saves minutes on rebuilds when only source code changes.
COPY package.json package-lock.json* ./

# Install all dependencies (including devDependencies for building).
RUN npm install

# NOW copy the rest of the source code.
COPY . .

# Set the API URL that the frontend will use.
# In Docker Compose, the backend runs on port 5000.
ENV REACT_APP_API_URL=http://localhost:5000/api

# Build the production-optimized bundle.
# This compiles TypeScript, tree-shakes unused code, minifies everything.
# Output goes to the /app/build directory.
RUN npm run build

# ============================
# STAGE 2: PRODUCTION (nginx)
# ============================
FROM nginx:alpine

# Copy the built static files from Stage 1 into nginx's serving directory.
COPY --from=build /app/build /usr/share/nginx/html

# Custom nginx config to handle React Router (SPA routing).
# Without this, refreshing on /patients would give a 404 because nginx
# would look for a file at /patients/index.html which doesn't exist.
# The "try_files" directive tells nginx: "If the file doesn't exist,
# just serve index.html and let React Router handle the URL."
COPY nginx.conf /etc/nginx/conf.d/default.conf

# nginx runs on port 80 by default.
EXPOSE 80

# Start nginx in the foreground (not as a daemon).
CMD ["nginx", "-g", "daemon off;"]
