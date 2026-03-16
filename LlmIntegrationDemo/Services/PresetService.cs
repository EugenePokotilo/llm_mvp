using LlmIntegrationDemo.Models;

namespace LlmIntegrationDemo.Services;

/// <summary>
/// Service providing pre-built task presets for testing
/// </summary>
public class PresetService
{
    public List<WorkItemPreset> GetPresets()
    {
        return new List<WorkItemPreset>
        {
            new WorkItemPreset
            {
                Name = "Simple Task - Login Feature",
                Description = "Basic task without hierarchy",
                WorkItem = new WorkItem
                {
                    Title = "Implement user login",
                    Description = "Add login form with email and password",
                    Type = WorkItemType.Task
                }
            },
            new WorkItemPreset
            {
                Name = "Task with Objective Context",
                Description = "Task nested under an objective",
                WorkItem = new WorkItem
                {
                    Title = "",
                    Description = "Create API endpoint for fetching user profile data including avatar, bio, contact info",
                    Type = WorkItemType.Task,
                    Parent = new WorkItem
                    {
                        Title = "User Profile Management System",
                        Description = "Implement comprehensive user profile features allowing users to view and edit their personal information, preferences, and account settings",
                        Type = WorkItemType.Objective
                    }
                }
            },
            new WorkItemPreset
            {
                Name = "Task with Full Hierarchy",
                Description = "Complete stream -> objective -> task hierarchy",
                WorkItem = new WorkItem
                {
                    Title = "",
                    Description = "Implement shopping cart add/remove items functionality with quantity controls",
                    Type = WorkItemType.Task,
                    Parent = new WorkItem
                    {
                        Title = "E-commerce Shopping Experience",
                        Description = "Build complete online shopping workflow from product browsing to checkout",
                        Type = WorkItemType.Objective,
                        Parent = new WorkItem
                        {
                            Title = "Q1 2026 E-commerce Platform Launch",
                            Description = "Launch full-featured e-commerce platform with product catalog, shopping cart, payment processing, and order management",
                            Type = WorkItemType.Stream
                        }
                    }
                }
            },
            new WorkItemPreset
            {
                Name = "Task with Predecessors",
                Description = "Task that depends on previous tasks",
                WorkItem = new WorkItem
                {
                    Title = "",
                    Description = "Implement payment gateway integration with Stripe for credit card processing",
                    Type = WorkItemType.Task,
                    Parent = new WorkItem
                    {
                        Title = "Payment Processing",
                        Description = "Secure payment handling system supporting multiple payment methods",
                        Type = WorkItemType.Objective
                    },
                    Predecessors = new List<WorkItem>
                    {
                        new WorkItem
                        {
                            Title = "Set up SSL certificates",
                            Description = "Configure SSL/TLS encryption for secure data transmission",
                            Type = WorkItemType.Task
                        },
                        new WorkItem
                        {
                            Title = "Implement cart checkout flow",
                            Description = "Create checkout UI with order summary and shipping details",
                            Type = WorkItemType.Task
                        }
                    }
                }
            },
            new WorkItemPreset
            {
                Name = "Complex Task - Notification System",
                Description = "Feature task with rich context",
                WorkItem = new WorkItem
                {
                    Title = "",
                    Description = "Real-time notification system for order updates",
                    Type = WorkItemType.Task,
                    Parent = new WorkItem
                    {
                        Title = "Customer Communication",
                        Description = "Multi-channel communication system for customer engagement including email, SMS, and push notifications",
                        Type = WorkItemType.Objective,
                        Parent = new WorkItem
                        {
                            Title = "Q1 2026 E-commerce Platform Launch",
                            Description = "Launch full-featured e-commerce platform",
                            Type = WorkItemType.Stream
                        }
                    },
                    Predecessors = new List<WorkItem>
                    {
                        new WorkItem
                        {
                            Title = "Set up WebSocket server",
                            Description = "Configure real-time communication infrastructure",
                            Type = WorkItemType.Task
                        }
                    }
                }
            },
            new WorkItemPreset
            {
                Name = "Bug Fix Task",
                Description = "Maintenance task for fixing defects",
                WorkItem = new WorkItem
                {
                    Title = "",
                    Description = "Fix cart not updating when user changes product quantity rapidly",
                    Type = WorkItemType.Task,
                    Parent = new WorkItem
                    {
                        Title = "Shopping Cart Fixes",
                        Description = "Address critical bugs in shopping cart functionality",
                        Type = WorkItemType.Objective
                    }
                }
            },
            new WorkItemPreset
            {
                Name = "API Integration Task",
                Description = "Third-party service integration",
                WorkItem = new WorkItem
                {
                    Title = "",
                    Description = "Connect to shipping provider API for real-time shipping cost calculation",
                    Type = WorkItemType.Task,
                    Parent = new WorkItem
                    {
                        Title = "Order Fulfillment",
                        Description = "Complete order processing and shipping management system",
                        Type = WorkItemType.Objective
                    },
                    Predecessors = new List<WorkItem>
                    {
                        new WorkItem
                        {
                            Title = "Design shipping cost model",
                            Description = "Define business rules for shipping cost calculation",
                            Type = WorkItemType.Task
                        }
                    }
                }
            },
            new WorkItemPreset
            {
                Name = "Security Task",
                Description = "Security enhancement task",
                WorkItem = new WorkItem
                {
                    Title = "",
                    Description = "Add two-factor authentication to user accounts",
                    Type = WorkItemType.Task,
                    Parent = new WorkItem
                    {
                        Title = "Security Hardening",
                        Description = "Enhance platform security with modern authentication and authorization mechanisms",
                        Type = WorkItemType.Objective
                    },
                    Predecessors = new List<WorkItem>
                    {
                        new WorkItem
                        {
                            Title = "Implement SMS service integration",
                            Description = "Set up Twilio for sending verification codes",
                            Type = WorkItemType.Task
                        }
                    }
                }
            },
            new WorkItemPreset
            {
                Name = "Performance Task",
                Description = "Performance optimization task",
                WorkItem = new WorkItem
                {
                    Title = "",
                    Description = "Optimize product search queries - currently taking 3+ seconds",
                    Type = WorkItemType.Task,
                    Parent = new WorkItem
                    {
                        Title = "Platform Performance Optimization",
                        Description = "Improve response times and resource utilization across the platform",
                        Type = WorkItemType.Objective
                    }
                }
            },
            new WorkItemPreset
            {
                Name = "Data Migration Task",
                Description = "Database migration task",
                WorkItem = new WorkItem
                {
                    Title = "",
                    Description = "Migrate legacy customer data to new user profile schema",
                    Type = WorkItemType.Task,
                    Parent = new WorkItem
                    {
                        Title = "Database Modernization",
                        Description = "Upgrade database schema and migrate historical data",
                        Type = WorkItemType.Objective
                    },
                    Predecessors = new List<WorkItem>
                    {
                        new WorkItem
                        {
                            Title = "Design new database schema",
                            Description = "Create normalized schema for user profiles",
                            Type = WorkItemType.Task
                        },
                        new WorkItem
                        {
                            Title = "Set up staging environment",
                            Description = "Configure test environment for migration validation",
                            Type = WorkItemType.Task
                        }
                    }
                }
            }
        };
    }
}

/// <summary>
/// Pre-built work item preset for UI selection
/// </summary>
public class WorkItemPreset
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public WorkItem WorkItem { get; set; } = new();
}
