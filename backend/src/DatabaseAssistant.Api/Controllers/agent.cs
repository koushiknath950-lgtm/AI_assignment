using Anthropic.SDK.Messaging;
using DatabaseAssistant.Application.Agents;

public class DatabaseAgent
{

    private ClaudeClient claude;

    private ToolExecutor executor;



    public async Task<string> Run(
        string userInput)
    {


        var messages =
        new List<Message>();


        // Human message

        messages.Add(
        new Message
        {
            Role = "user",

            Content = userInput
        });



        while (true)
        {


            // Send conversation to Claude


            var response =
            await claude.Messages.CreateAsync(
            new()
            {

                Messages = messages,


                Tools =
             [
               "search_customer",

   "get_orders"
             ]

            });



            // Save Claude response


            messages.Add(
                response.Message
            );



            //
            // CASE 1:
            // Claude wants a tool
            //

            if (response.StopReason
                == "tool_use")
            {


                foreach (var toolCall
                        in response.ToolCalls)
                {


                    // Execute local function


                    var result =
                    await executor.Execute(

                        toolCall.Name,

                        toolCall.Input

                    );
