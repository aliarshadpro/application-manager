# syntax=docker/dockerfile:1

################################################################################
# Versions
ARG BUN_VERSION=latest

################################################################################
# Base stage - Bun as the package manager and build runtime
FROM oven/bun:${BUN_VERSION:-latest} AS bun
WORKDIR /usr/src/app

################################################################################
# deps stage - production dependencies only (used by the SSR runtime)
#
# - --production excludes devDependencies, keeping the final image slim.
# - --ignore-scripts prevents lifecycle scripts (e.g. husky prepare) from
#   running in a Docker environment where there is no git repo.
FROM bun AS deps
COPY package.json bun.lock ./
RUN --mount=type=cache,target=/root/.bun/install/cache \
    bun install --frozen-lockfile --production --ignore-scripts

################################################################################
# deps-dev stage - all dependencies (needed by the Angular/Nx build tooling)
FROM bun AS deps-dev
COPY package.json bun.lock ./
RUN --mount=type=cache,target=/root/.bun/install/cache \
    bun install --frozen-lockfile --ignore-scripts

################################################################################
# build stage - compile the Angular app using Node.js + Nx
#
# Node.js is required (not Bun) because @angular/build uses Node's memory:///
# custom module protocol for SSR route extraction; Bun does not support it.
# NX_API_TARGET is baked into the bundle at build time (see prepareRemoteUrl()).
# Pass it via: docker build --build-arg NX_API_TARGET=https://your-gateway
FROM node:lts-alpine AS build
WORKDIR /usr/src/app
COPY --from=deps-dev /usr/src/app/node_modules ./node_modules
COPY . .

ARG BUILD_MODE=production
ARG NX_API_TARGET=''
ENV NX_API_TARGET=${NX_API_TARGET}

RUN NX_DAEMON=false npx nx build manager-web --configuration=${BUILD_MODE}

################################################################################
# final stage - minimal Node.js runtime image for Angular SSR
#
# We use a plain node:alpine image (not bun) because the SSR server.mjs is a
# standard Node.js script; bun is not needed at runtime.
FROM node:lts-alpine AS final
ENV NODE_ENV=production
WORKDIR /app

# Copy only the production node_modules (no devDependencies)
COPY --from=deps /usr/src/app/node_modules ./node_modules

# Copy the compiled Angular SSR bundle
COPY --from=build /usr/src/app/dist/manager-web ./dist/manager-web

EXPOSE 8000
ENTRYPOINT ["node", "dist/manager-web/server/server.mjs"]
