# MondoCore.Configuration
  Create a configuration manifest to validate configuration (app settings).
 
<br>


### Manifest

```
using MondoCore.Configuration

var manifest = new Manifest(resourceFactory.GetResourceStream("manifest.json"));

manifest.Validate(manifest);
```

#### Schema

```
[
  {  
	"name":       "ServiceBusConnectionString",
	"type":       "string",
	"required":    true,
	"startswith": "Endpoint=sb://"
	"endswith":   "bob"
	"contains":   "fred"
  },

  {
  	"name":       "Environment",
  	"type":       "string",
  	"required":   true,
  	"oneof":      "dev,test,stage,prod"
  },

  {  
	"name":       "MaxRetries",
	"type":       "int",
	"required":    false,
	"min":         3
	"max":         20
  }
]
```


##### name
The name of the configuration setting. This should match the name of the configuration setting in your configuration (app settings) file. This property is required.

##### type
The type of the configuration setting. This should match the type of the configuration setting in your configuration (app settings) file. This property is required.

Valid types are:

- string
- int
- bool
- decimal
- email
- url
- regex

##### required	
A boolean value indicating whether the configuration setting is required. If true, the configuration setting must be present in the configuration (app settings) file. This property defaults to true.
	
##### startswith
A string value that the configuration setting must start with. This property is optional. Only valid for string, email, url and regex type configuration settings.
	
##### endswith
A string value that the configuration setting must end with. This property is optional. Only valid for string, email, url and regex type configuration settings.
	
##### contains
A string value that the configuration setting must contain. This property is optional. Only valid for string, email, url and regex type configuration settings.
	
##### oneof
A comma delimited list of values that the configuration setting must be. This property is optional. Only valid for string type configuration settings.
	
##### min
The minimum value of an integer configuration setting. This property is optional. Only valid for int and decimal type configuration settings.
	
##### max
The maximum value of an integer configuration setting. This property is optional. Only valid for int and decimal type configuration settings.

##### pattern
A regular expression pattern that the configuration setting must match. This property is required for regex types. Only valid for regex type configuration settings.

License
----

MIT
