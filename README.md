# WWI-API

## About WWI-API

WWI-API is a .NET 9 Web API that uses the Wide World Importers database. Our team is developing API endpoints for a customer order portal so customers can find their orders and check delivery progress.

## The Development Team

**Team DCR**

| Member | Role | Main work |
| --- | --- | --- |
| Vu Cong Bui | Lead Developer | Repository setup, delivery status feature, and pull request reviews |
| Vi Nguyen | Developer | Search orders by customer feature |
| Dhipanita Chakma | Operations Specialist | README, task list, and GitHub Actions pipeline |

## Project Vision

Our vision is a Customer Order Portal that lets WWI customers search for orders, view delivery status, reorder items, and remove unwanted items. In this iteration, our team is working on order search and delivery status.

## Current Features

The two user stories chosen for this iteration are:

1. **Search orders by customer:** As a customer, I want to search for my orders so I can see my recent orders and their details.
2. **View delivery status:** As a customer, I want to see the delivery status of my order so I can track its progress.

## Branching Convention

We create a separate branch for each change:

- `feature/<name>` for an API feature
- `ops/<name>` for operations work, such as `ops/readme`
- `setup/<name>` for project setup

We push changes to our branches and create pull requests into `main`. A teammate reviews the pull request, and we check that the GitHub Actions workflow passes before merging.