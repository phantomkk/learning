
Given a voz thread
https://voz.vn/t/no-sex-vitamin-gai-xinh-moi-ngay-cho-%C4%91oi-mat-sang-khoe-%C4%91ep.783806/page-547
The thread endpoint and "page-" should be dynamic configure by parameters
Write a module to crawl the image from from a specific thread on the voz forum.
Examine file: page-sample.html to know how to crawl
These are the html structure to crawl:
	Root: div class=p-body-main p-body-main--withSidebar => div class=message-inner
	For each post:
        Info container: div class=message-cell message-cell--user
            user profile url: a class=username 
            user name: a class=username > span => inner text
            avatar: a class=avatar avatar--m => img src
        Post container: div class=message-cell message-cell--main
            Time: time class=u-dt
            Content: div class=bbWrapper

Use playwright to parse the content, write api endpoint, crawl the url then store and response to a json data