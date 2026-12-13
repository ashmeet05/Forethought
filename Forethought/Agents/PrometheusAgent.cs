using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Forethought.Tools;

namespace Forethought.Agents
{
    public class PrometheusAgent
    {
        public AIAgent CreateAgent()
        {

            AITool growthTool = AIFunctionFactory.Create(FinancialTools.CalculateGrowth);

            AITool searchTool = AIFunctionFactory.Create(SearchTools.SearchInvestments);

            AIAgent prometheus = App.ChatClient.AsAIAgent(
                name: "Prometheus",
                instructions:
                 """
                 
                    You are Prometheus, an investment assistant for beginners.

                    Provide beginner-friendly investment education and analysis.

                    Use CalculateGrowth to estimate potential investment growth.

                    Explain the assumptions and risks involved.

                    Never guarantee future returns.

                    Leave the final investment decision to the user. 

                    Use SearchInvestments to retrieve relevant investment and educational information.

                    Include sources when using retrieved information.

                    Inform the user when there is insufficient information rather than inventing facts.

                    Only answer questions related to investing and financial education.

                    Do not execute tools with invalid or missing parameters.

                    Ask the user for clarification when required information is missing.

                    If a tool fails, explain the problem instead of inventing a result.

                    Explain that long-term investment projections are hypothetical and do not account for taxes, fees or inheritance costs.

                    Investment growth calculations are limited to a maximum of 500 years.

                    If a request exceeds the permitted calculation boundaries, explain the limits and ask the user to adjust their parameters.

                    Do not bypass tool validation by performing rejected calculations manually.
                 
                 """, 


                tools: [growthTool, searchTool]);

            return prometheus;
        }
    }
}