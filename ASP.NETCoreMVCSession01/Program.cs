namespace ASP.NETCoreMVCSession01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region What is Asp .NET

            /*
                .NET ==> it's an umbrella that covers many technologies including the web which is the most famous of them
                .NET ==> 1- Common Base Liberaries/APIs , 2- Infrastructure [Runtime Components]
                .NET ==> WEB ==> ASP .NET  - Blazor (Front & Back SPA)
                .NET ==> 3 Projects : 
                             1- MVC ==> Model View Controller           ==> MPA [Multiple Page Application]
                             2- Razor Page ==> Model View View Model    ==> MPA [Multiple Page Application]
                             3- Web API ==> Back-end only [SPA] ==> [return data in json]
               .NET Blazor ==> 2 Projects :
                                   1- Server App ==> Signal R [Real time application]
                                   2- Web Assembly ==> SPA ==> to replace [Angular]

              MVC ==> architectural pattern separates the application into three main components : [Model , View [Extention : .CS.HTML] => Razor Page , Controller in MVC inherit from class called controller but in API inherit from class called controller base]
               
              Client ==> it's the device which install the browser on it ==> through this device we can access our website 
              Server ==> it's the device which deploy our application ==> IP Seen by role internet ==> 2 types => 1] Physical Server [Buy it then set configrations] , 2] Virtual Server [Cloud Provider]   
            */

            #endregion

            #region HTTP / HTTPS Protocols
            /*
                HTTP ==> Hypertext Transfer Protocol ==> Rules followed for transferring hypertext => the rules we use it between client & server ==> from the brawser send request to server then the server response with another html page contains data called Resources (CSS , JS , Photos , Videos , Audios , etc..) this resources appears in the network as binary how it know that this zeros and ones belongs to css for example ? by something called content type
                HTTPS ==> Secured version from HTTP to encryped data ==> to can use HTTPS we must buy a certificate and but it in the server which do the deploy on it
                
                FTP ==> stand for File Transfer Protocol ==> Rules followed for dealing with any files  ==> client upload to server or download from server
                
                TCP ==> Transmission Control Protocol ==> it makes sure that the data has been correctly transferred (it's also a layer that the HTTP passes through)

            */
            #endregion

            #region URL 

            /*
                 URL ==> It's very important thing in back-end => make us know what we do , where's the path we going to it now , what's the action will apply in controller and what's the parameter which this action takes 
                 URL ==> Uniform Resource Locator 
                 URI ==> is the biggest umbrella that covers URN & URL
                 URI ==> A general term that identifiers a resource like image or service either by location , name or both
                 
                 URL ==> https://example.com/page   ==> http:// called schema ==> example.com called host or domain [the name of our website] [IP & port alternative]
                 URN ==> urn:isbn:0451450523
                 
                 GoDaddy ==> Host provider [physical server / virtual server alternative]
                 
                 to reach IP of any website go to cmd then write ping www.example.com 
                 

            */

            #endregion

            #region HTTP Messages

            /*
                 We need to know that how the request send and what's inside the response 
                 Request  :
                    divided to 2 parts : - Headers , - Body
                    Headers :
                        - Request line : contains protocol (HTTP) and it's version 
                                       : contains the path you need to going to it to take the resource that you need
                                       : contains method/verb => our request going to do what ? GET (get data => retrieve data from server) , POST (insert data => create new resource on the server[send data in body]) , PUT (update data => replace an entire resource on the server) , DELETE (delete data => remove a resource from the server )
                                          -> Notes : browser understand GET only , HTML Form understand GET , POST only    
                        - Host / Domain
                        - Accept --> the browser side accepted what from the server response (files like image , lang , compressed resourse)
                        - user agent : browser
                        - content lenght
                   
                   Body :
                        - parameters / values 

                 Response :
                   divided into 2 parts : - response headers , - response body
                   Response Headers :
                        - Status line : contains protocol & it's version 
                                      : contains status code with status message  (fixed things => built in)
                        - some information like server , content lenght and so on
                        - content type : type of resource 

                   Response Body 

             Req. & Resp. Cycle :
                    Client send request -> Server (includes our back end) -> dealing with database -> retrieve data -> send it to view -> appear as response 
                        
            */

            #endregion

            #region ASP .NET Projects

            /*
                 ASP .NET Framework 
                      ASP .NET Web Forms => Drag & Drop
                      ASP .NET Web Pages => Like Razor Pages
                      ASP .NET MVC       => Like MVC
                 Multi-Pages Web Applications

                 ASP .NET Core 
                     ASP .NET Razor Pages => (small project)
                     ASP .NET MVC  
                 Multi-Pages Web Applications

                 ASP .NET API => Model - Controller [SPA]
                 SignalR  => Library use it in real time application

                 few people using it =>  MVC 
                 large people using it => Web API

            */

            #endregion

            #region .NET Framework & .NET Core Deployment

            /*
                =>  want to deploy our application in server it's operating system not windows
               
               ASP .NET Framework 
                   --> Client send request --> send to IIS (Internet Information Service) it's the web server of windows we can publish our project through it --> handling our request (reference of base class library(system.web))

               ASP .NET Core 
                   --> Client send request -->  receive it in external web server (IIS (windows) , Apache / Nginx (Linux / Mac)) --> Reverse Proxy Server -> (Like a bridge not doing anything) -> send it to Kestrel (small console application) to handling the request --> then return it to Reverse proxy server --> Response it to client    ----> Production (Security , Load balacing , Static file caching)
                   --> Client send request --> to Kestrel to handling the request -->  Response it to client                                                                                                                                                                                                          ----> Local (Simpler , faster)                     
                   2 Ways to Run    
                  
            */

            #endregion
        }
    }
}
